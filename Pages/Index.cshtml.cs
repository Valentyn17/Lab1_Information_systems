using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lab1.Pages;

public class IndexModel : PageModel
{
    public League.Result[] Matches { get; private set; } = System.Array.Empty<League.Result>();
    public League.Row[] Table { get; private set; } = System.Array.Empty<League.Row>();

    public void OnGet()
    {
        Matches = League.Results();
        Table = League.Standings();
    }
}
