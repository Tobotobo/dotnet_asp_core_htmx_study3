using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages.Paging;

public class IndexModel : PageModel
{
    private const int PageSize = 5;

    private static readonly UserItem[] AllUsers = Enumerable.Range(1, 23)
        .Select(i => new UserItem(i, $"ユーザー {i:00}", $"user{i:00}@example.com", i % 5 == 1 ? "管理者" : "一般"))
        .ToArray();

    public IReadOnlyList<UserItem> Users { get; private set; } = [];
    public int TotalCount => AllUsers.Length;
    public int TotalPages => (TotalCount + PageSize - 1) / PageSize;

    // "page" は Razor Pages がルート値として使うため、別の名前にする
    public int PageNumber { get; private set; }

    public void OnGet(int pageNumber = 1)
    {
        PageNumber = Math.Clamp(pageNumber, 1, TotalPages);
        Users = AllUsers.Skip((PageNumber - 1) * PageSize).Take(PageSize).ToArray();
    }

    public sealed record UserItem(int Id, string Name, string Email, string Role);
}
