using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages.Search;

public class IndexModel : PageModel
{
    private static readonly UserItem[] AllUsers =
    [
        new(1, "山田 太郎", "taro.yamada@example.com", "管理者"),
        new(2, "佐藤 花子", "hanako.sato@example.com", "一般"),
        new(3, "鈴木 一郎", "ichiro.suzuki@example.com", "一般"),
    ];

    public IReadOnlyList<UserItem> Users { get; private set; } = [];

    public PartialViewResult OnGetSearch(string? keyword)
    {
        IReadOnlyList<UserItem> result = string.IsNullOrWhiteSpace(keyword)
            ? AllUsers
            : AllUsers.Where(u =>
                u.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                u.Role.Contains(keyword, StringComparison.OrdinalIgnoreCase))
              .ToArray();

        return Partial("_UserList", result);
    }

    public sealed record UserItem(int Id, string Name, string Email, string Role);
}