# Click Me

## 概要

ボタンをクリックするとサーバーへ POST 送信し、ボタン自身を「Clicked!」（無効状態）へ差し替える、htmx の最小構成サンプルです。

## 処理の流れ

1. 「Click Me」ボタンをクリックすると、`hx-post` で `OnPostClicked` ハンドラーへ非同期 POST を送信します。
2. サーバーは部分ビュー `_ClickedButton.cshtml`（`disabled` なボタン）を返します。
3. `hx-swap="outerHTML"` により、クリックしたボタン要素そのものが応答の HTML で置き換わります。

## 技術・htmx の補足

- **`hx-post` + `hx-swap="outerHTML"`**: `hx-target` を省略すると操作した要素自身が更新対象になります。`outerHTML` を指定することで、ボタン自体を新しい要素へ差し替えられます。
- **部分ビューの返却 (`Partial`)**: Razor Pages のハンドラーから `Partial("_ClickedButton", "Clicked!")` を返すことで、レイアウトを含まない HTML 断片だけを返却します。
- **CSRF トークン**: POST リクエストに必要な `RequestVerificationToken` ヘッダーは、`Pages/Shared/_Layout.cshtml` の `hx-headers:inherited` から自動で引き継がれます。

## ファイル構成

- `Index.cshtml` / `Index.cshtml.cs`: 画面本体と `OnPostClicked` ハンドラー
- `_ClickedButton.cshtml`: クリック後に差し替える無効化ボタンの部分ビュー
