using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages;

public class ClickMeModel(IAntiforgery antiforgery) : PageModel
{
    public string? RequestVerificationToken { get; private set; }

    public void OnGet()
    {
        RequestVerificationToken = antiforgery.GetAndStoreTokens(HttpContext).RequestToken;
    }

    public IActionResult OnPostClicked()
    {
        var html = """
            <button type="button" disabled>
                Clicked!
            </button>
            """;

        return Content(html, "text/html; charset=utf-8");
    }
}