using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages.List;

public class IndexModel : PageModel
{
    public IReadOnlyList<UserItem> Users { get; private set; } = [];

    public void OnGet()
    {
        Users =
        [
            new(1, "山田 太郎", "taro.yamada@example.com", "管理者"),
            new(2, "佐藤 花子", "hanako.sato@example.com", "一般"),
            new(3, "鈴木 一郎", "ichiro.suzuki@example.com", "一般"),
        ];
    }

    public sealed record UserItem(int Id, string Name, string Email, string Role);
}