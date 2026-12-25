using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages.SearchHistory;

public class IndexModel : PageModel
{
    private static readonly UserItem[] AllUsers =
    [
        new(1, "山田 太郎", "taro.yamada@example.com", "管理者"),
        new(2, "佐藤 花子", "hanako.sato@example.com", "一般"),
        new(3, "鈴木 一郎", "ichiro.suzuki@example.com", "一般"),
        new(4, "高橋 美咲", "misaki.takahashi@example.com", "編集者"),
        new(5, "伊藤 健太", "kenta.ito@example.com", "管理者"),
        new(6, "渡辺 直美", "naomi.watanabe@example.com", "編集者"),
    ];

    public static readonly string[] Roles = ["管理者", "編集者", "一般"];

    public string Keyword { get; private set; } = "";
    public string Role { get; private set; } = "";
    public int TotalCount => AllUsers.Length;
    public IReadOnlyList<UserItem> Users { get; private set; } = [];

    public void OnGet(string? keyword = null, string? role = null)
    {
        Keyword = keyword?.Trim() ?? "";
        Role = Roles.Contains(role) ? role! : "";

        IEnumerable<UserItem> query = AllUsers;

        if (!string.IsNullOrEmpty(Keyword))
        {
            query = query.Where(u =>
                u.Name.Contains(Keyword, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(Keyword, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrEmpty(Role))
        {
            query = query.Where(u => u.Role == Role);
        }

        Users = query.ToArray();
    }

    public sealed record UserItem(int Id, string Name, string Email, string Role);
}
