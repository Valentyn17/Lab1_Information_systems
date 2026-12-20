using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace Lab1.Controllers;

[ApiController]
[Route("api/matches")]
public class MatchesController : ControllerBase
{
    private readonly ILogger<MatchesController> _logger;

    public MatchesController(ILogger<MatchesController> logger)
    {
        _logger = logger;
    }

    public record Team(string Name, string Initials, string Color);
    public record Game(int Day, int HomeTeam, int AwayTeam, int HomeGoals, int AwayGoals);

    private static readonly Team[] Teams =
    {
        new("Kyiv Falcons", "KF", "#1546ab"),
        new("Lviv Lions", "LL", "#ad3720"),
        new("Odesa Waves", "OW", "#007468"),
        new("Dnipro Stars", "DS", "#6740b2"),
        new("Kharkiv City", "KC", "#a45108"),
        new("Poltava Forest", "PF", "#315732")
    };

    private static readonly Game[] Games =
    {
        new(1, 0, 5, 3, 1), new(1, 1, 4, 2, 0), new(1, 2, 3, 1, 1),
        new(2, 4, 0, 1, 2), new(2, 3, 5, 0, 1), new(2, 1, 2, 2, 2),
        new(3, 0, 1, 2, 1), new(3, 2, 5, 3, 0), new(3, 4, 3, 1, 1)
    };

    [HttpGet]
    public IActionResult GetMatches([FromQuery] int? day = null)
    {
        var games = Games.Where(g => day == null || g.Day == day)
            .Select(g => new
            {
                g.Day,
                Home = Teams[g.HomeTeam],
                Away = Teams[g.AwayTeam],
                g.HomeGoals,
                g.AwayGoals
            }).ToArray();

        if (games.Length == 0)
        {
            _logger.LogWarning("Unknown matchday {Day}", day);
            return NotFound(new { message = "Matchday not found." });
        }

        _logger.LogInformation("Returned {Count} matches for matchday {Day}", games.Length, day);
        return Ok(games);
    }

    [HttpGet("standings")]
    public IActionResult GetStandings()
    {
        var table = Teams.Select((team, id) =>
        {
            var scores = Games.Where(g => g.HomeTeam == id || g.AwayTeam == id)
                .Select(g => g.HomeTeam == id
                    ? (Scored: g.HomeGoals, Allowed: g.AwayGoals)
                    : (Scored: g.AwayGoals, Allowed: g.HomeGoals))
                .ToArray();

            int wins = scores.Count(s => s.Scored > s.Allowed);
            int draws = scores.Count(s => s.Scored == s.Allowed);
            int goals = scores.Sum(s => s.Scored);
            return new
            {
                Team = team,
                Played = scores.Length,
                Wins = wins,
                Draws = draws,
                Losses = scores.Length - wins - draws,
                Goals = goals,
                GoalDifference = goals - scores.Sum(s => s.Allowed),
                Points = wins * 3 + draws
            };
        }).OrderByDescending(r => r.Points)
          .ThenByDescending(r => r.GoalDifference)
          .ThenByDescending(r => r.Goals)
          .ToArray();

        _logger.LogInformation("Calculated standings for {Count} clubs", table.Length);
        return Ok(table);
    }
}
