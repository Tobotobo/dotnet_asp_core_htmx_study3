using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages.ClickMe;

public class IndexModel() : PageModel
{
    public IActionResult OnPostClicked()
    {
        return Partial("_ClickedButton", "Clicked!");
    }
}