using System.Linq;
namespace Lab1;

public static class League
{
    public record Team(string Name, string Initials, string Color);
    public record Game(int Day, int Home, int Away, int HomeGoals, int AwayGoals);

    private static readonly Team[] Teams =
    {
        new("Kyiv Falcons", "KF", "#1546ab"),
        new("Lviv Lions", "LL", "#ad3720"),
        new("Odesa Waves", "OW", "#007468"),
        new("Dnipro Stars", "DS", "#6740b2"),
        new("Kharkiv City", "KC", "#a45108"),
        new("Poltava Forest", "PF", "#315732")
    };

    // Home and Away are zero-based indexes into Teams.
    private static readonly Game[] Games =
    {
        new(1, 0, 5, 3, 1), new(1, 1, 4, 2, 0), new(1, 2, 3, 1, 1),
        new(2, 4, 0, 1, 2), new(2, 3, 5, 0, 1), new(2, 1, 2, 2, 2),
        new(3, 0, 1, 2, 1), new(3, 2, 5, 3, 0), new(3, 4, 3, 1, 1)
    };

    public record Result(int Day, Team Home, Team Away, int HomeGoals, int AwayGoals);
    public record Row(Team Team, int Played, int Wins, int Draws, int Losses,
                      int Goals, int GoalDifference, int Points);

    public static Result[] Results(int? day = null) =>
        Games.Where(g => day == null || g.Day == day)
             .Select(g => new Result(g.Day, Teams[g.Home], Teams[g.Away], g.HomeGoals, g.AwayGoals))
             .ToArray();

    public static Row[] Standings()
    {
        return Teams.Select((team, id) =>
        {
            var scores = Games.Where(g => g.Home == id || g.Away == id)
                .Select(g => g.Home == id
                    ? (Scored: g.HomeGoals, Allowed: g.AwayGoals)
                    : (Scored: g.AwayGoals, Allowed: g.HomeGoals)).ToArray();
            int wins = scores.Count(s => s.Scored > s.Allowed);
            int draws = scores.Count(s => s.Scored == s.Allowed);
            int goals = scores.Sum(s => s.Scored);
            return new Row(team, scores.Length, wins, draws, scores.Length - wins - draws,
                goals, goals - scores.Sum(s => s.Allowed), wins * 3 + draws);
        }).OrderByDescending(r => r.Points)
          .ThenByDescending(r => r.GoalDifference)
          .ThenByDescending(r => r.Goals).ToArray();
    }
}

