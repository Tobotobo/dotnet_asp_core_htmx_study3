using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Pages.Edit;

public class IndexModel : PageModel
{
    // 勉強用サンプルのためメモリ上に保持（実運用ではDB等を使用）
    private static readonly List<UserItem> _users =
    [
        new(1, "山田 太郎", "taro.yamada@example.com", "管理者"),
        new(2, "佐藤 花子", "hanako.sato@example.com", "一般"),
        new(3, "鈴木 一郎", "ichiro.suzuki@example.com", "一般"),
    ];

    public IReadOnlyList<UserItem> Users => _users;

    public void OnGet()
    {
    }

    // 編集ダイアログの中身を返す
    public IActionResult OnGetEdit(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user is null) return NotFound();

        return Partial("_EditDialog", user);
    }

    // 更新して該当の1行（<tr>）だけを返す
    public IActionResult OnPostEdit(int id, string name, string email, string role)
    {
        var index = _users.FindIndex(u => u.Id == id);
        if (index < 0) return NotFound();

        var updated = new UserItem(id, name, email, role);
        _users[index] = updated;

        return Partial("_EditResult", updated);
    }

    public sealed record UserItem(int Id, string Name, string Email, string Role);
}