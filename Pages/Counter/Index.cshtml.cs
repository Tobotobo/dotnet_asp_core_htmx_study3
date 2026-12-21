using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages.Counter;

public class IndexModel : PageModel
{
    [BindProperty]
    public int Count { get; set; }

    public void OnPostIncrement()
    {
        Count++;
    }

    public void OnPostDecrement()
    {
        Count--;
    }
}