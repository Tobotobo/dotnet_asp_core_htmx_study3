# dotnet_asp_core_htmx_study3

※作成中

## 概要

* ASP.NET Core (.NET 10) + Razor Pages (SSR) + htmx v4
* 前々回の構成をベースに、検索画面などよくある構成を htmx で構築してみる
* 前々回: [dotnet_asp_core_htmx_study1](https://github.com/Tobotobo/dotnet_asp_core_htmx_study1)

## 詳細

### プロジェクト作成

```sh
dotnet new globaljson --sdk-version 10.0.405 --roll-forward latestFeature
dotnet new gitignore
dotnet new web --no-https
```

### htmx の導入

wwwroot/js フォルダを作成
```sh
New-Item -ItemType Directory -Force wwwroot/js
```

htmx の導入
```sh
curl.exe -fL "https://cdn.jsdelivr.net/npm/htmx.org@4.0.2/dist/htmx.min.js" -o wwwroot/js/htmx.min.js
curl.exe -fL "https://raw.githubusercontent.com/bigskysoftware/htmx/v4.0.2/LICENSE" -o wwwroot/js/htmx.LICENSE.txt
```

### Razor Pages と 静的アセットを有効化

Program.cs を変更
```cs
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddPageRoute("/Index/Index", "");
});

var app = builder.Build();

app.MapStaticAssets();
app.MapRazorPages();

app.Run();
```

### 共通レイアウト

Pages/Shared/_Layout.cshtml を追加
```html
@inject Microsoft.AspNetCore.Antiforgery.IAntiforgery Antiforgery
@{
    var antiforgeryToken = Antiforgery.GetAndStoreTokens(Context).RequestToken;
}

<!DOCTYPE html>
<html lang="ja">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>@ViewData["Title"]</title>
    <script src="/js/htmx.min.js"></script>
</head>
<body hx-headers:inherited='{"RequestVerificationToken": "@antiforgeryToken"}'>
    @RenderBody()
</body>
</html>
```

※Antiforgery については以下を参照  
[ASP.NET Core でクロスサイト リクエスト フォージェリ (XSRF/CSRF) 攻撃を防止する](https://learn.microsoft.com/ja-jp/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0)

※`hx-headers:inherited` を使って CSRF トークンを伝播する方法は HTMX 公式に紹介がある  
https://four.htmx.org/reference/attributes/hx-headers/
> ### Inheritance
> デフォルトでは、hx-headers子要素には継承されません。:inheritedサブツリー内のすべてのhtmxリクエストにヘッダーを適用するには、修飾子を使用します。これは、CSRFトークンをページの一部に伝播させる場合に便利です。


Pages/_ViewStart.cshtml を追加
```html
@{
    Layout = "_Layout";
}
```

### Index ページの追加

Pages/Index/Index.cshtml
```html
@page
@{
    ViewData["Title"] = "Index";
}

<h1>INDEX</h1>

<ul>
    <li><a href="/clickme">Click Me</a></li>
    <li><a href="/counter">カウンター</a></li>
</ul>
```

### Counter ページの追加

Pages/Counter/Index.cshtml
```html
@page
@model MyApp.Pages.Counter.IndexModel
@{
    ViewData["Title"] = "カウンター";
}

<a href="/">戻る</a>

<h1>カウンター</h1>

<form id="counter"
      hx-target:inherited="#counter"
      hx-select:inherited="#counter"
      hx-swap="outerHTML">

    <input type="hidden" name="count" value="@Model.Count">

    <p>Current count: @Model.Count</p>

    <button type="button"
            hx-post="?handler=Increment">
        +1
    </button>

    <button type="button"
            hx-post="?handler=Decrement">
        -1
    </button>
</form>
```

Pages/Counter/Index.cshtml.cs
```cs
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
```

### 実行

```sh
dotnet run
```