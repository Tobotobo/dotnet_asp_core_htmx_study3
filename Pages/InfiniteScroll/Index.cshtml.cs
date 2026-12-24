using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages.InfiniteScroll;

public class IndexModel : PageModel
{
    private const int PageSize = 30;

    private static readonly UserItem[] AllUsers = Enumerable.Range(1, 100)
        .Select(i => new UserItem(i, $"ユーザー {i:000}", $"user{i:000}@example.com", i % 5 == 1 ? "管理者" : "一般"))
        .ToArray();

    public UserRows Rows { get; private set; } = new([], null);
    public int TotalCount => AllUsers.Length;

    public void OnGet()
    {
        Rows = GetRows(1);
    }

    public PartialViewResult OnGetMore(int pageNumber)
    {
        return Partial("_UserRows", GetRows(pageNumber));
    }

    private static UserRows GetRows(int pageNumber)
    {
        var totalPages = (AllUsers.Length + PageSize - 1) / PageSize;
        pageNumber = Math.Clamp(pageNumber, 1, totalPages);
        var users = AllUsers.Skip((pageNumber - 1) * PageSize).Take(PageSize).ToArray();

        return new(users, pageNumber < totalPages ? pageNumber + 1 : null);
    }

    public sealed record UserItem(int Id, string Name, string Email, string Role);

    public sealed record UserRows(IReadOnlyList<UserItem> Users, int? NextPageNumber);
}
