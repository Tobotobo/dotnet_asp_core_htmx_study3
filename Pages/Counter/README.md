# カウンター（Counter）

## 概要

`+1` / `-1` ボタンでカウントを増減するサンプルです。部分ビューを作らず、通常のページ応答から必要な領域だけを抽出して更新するパターンを示しています。

## 処理の流れ

1. フォーム内の `<input type="hidden" name="count">` で現在のカウント値を保持します。
2. `+1` / `-1` ボタンを押すと、`hx-post` が `OnPostIncrement` / `OnPostDecrement` へフォーム値を送信します。
3. PageModel の `[BindProperty]` で `Count` を受け取って増減し、通常のページ HTML を返します。
4. htmx が応答から `#counter` だけを抜き出して画面を部分更新します。

## 技術・htmx の補足

- **htmx v4 の `:inherited` 修飾子**: htmx v4 では属性は既定で子要素へ継承されません。親 `<form>` に `hx-target:inherited` と `hx-select:inherited` を付けることで、配下の各ボタンへ明示的に設定を共有しています。
- **`hx-select` による断片抽出**: サーバー側で専用の部分ビューを用意しなくても、ページ全体の HTML から `#counter` だけを抜き出して差し替えられます。
- **サーバー側での状態管理を省く構成**: 現在の値を `hidden` 項目で毎回送信することで、サーバーメモリやセッションを持たずにカウントを継続できます。

## ファイル構成

- `Index.cshtml` / `Index.cshtml.cs`: カウンター画面と `OnPostIncrement` / `OnPostDecrement` ハンドラー
