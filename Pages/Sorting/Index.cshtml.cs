using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages.Sorting;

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

    public static readonly SortColumn[] Columns =
    [
        new("id", "ID"),
        new("name", "氏名"),
        new("email", "メールアドレス"),
        new("role", "権限"),
    ];

    public IReadOnlyList<UserItem> Users { get; private set; } = [];
    public string SortBy { get; private set; } = "id";
    public string SortDir { get; private set; } = "asc";
    public bool IsDescending => SortDir == "desc";
    public string CurrentColumnLabel => Columns.First(c => c.Key == SortBy).Label;

    public void OnGet(string? sortBy = null, string? sortDir = null)
    {
        SortBy = sortBy?.ToLowerInvariant() switch
        {
            "id" or "name" or "email" or "role" => sortBy.ToLowerInvariant(),
            _ => "id",
        };
        SortDir = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase)
            ? "desc"
            : "asc";

        Users = (SortBy, IsDescending) switch
        {
            ("name", false) => AllUsers.OrderBy(u => u.Name, StringComparer.Ordinal).ThenBy(u => u.Id).ToArray(),
            ("name", true) => AllUsers.OrderByDescending(u => u.Name, StringComparer.Ordinal).ThenBy(u => u.Id).ToArray(),
            ("email", false) => AllUsers.OrderBy(u => u.Email, StringComparer.OrdinalIgnoreCase).ThenBy(u => u.Id).ToArray(),
            ("email", true) => AllUsers.OrderByDescending(u => u.Email, StringComparer.OrdinalIgnoreCase).ThenBy(u => u.Id).ToArray(),
            ("role", false) => AllUsers.OrderBy(u => u.Role, StringComparer.Ordinal).ThenBy(u => u.Id).ToArray(),
            ("role", true) => AllUsers.OrderByDescending(u => u.Role, StringComparer.Ordinal).ThenBy(u => u.Id).ToArray(),
            (_, true) => AllUsers.OrderByDescending(u => u.Id).ToArray(),
            _ => AllUsers.OrderBy(u => u.Id).ToArray(),
        };
    }

    public bool IsSortedBy(string columnKey) => SortBy == columnKey;

    public string GetNextSortDir(string columnKey) =>
        IsSortedBy(columnKey) && !IsDescending ? "desc" : "asc";

    public string? GetAriaSort(string columnKey) =>
        IsSortedBy(columnKey) ? (IsDescending ? "descending" : "ascending") : null;

    public sealed record SortColumn(string Key, string Label);
    public sealed record UserItem(int Id, string Name, string Email, string Role);
}
