# 編集（Edit）

## 概要

一覧の各行からモーダルダイアログを開いてユーザー情報を編集し、保存時に対象行の更新とダイアログのクローズを同時に行うサンプルです。

## 処理の流れ

1. 行の「編集」ボタンを押すと、HTML 標準の `command="show-modal"` で `<dialog>` を開きつつ、`hx-get` で `OnGetEdit` から編集フォーム（`_EditDialog.cshtml`）を取得して表示します。
2. 「キャンセル」ボタンは `command="close"` でそのままダイアログを閉じます。
3. 「保存」ボタンで `OnPostEdit` へ送信すると、サーバーがデータを更新し、`_EditResult.cshtml` を返します。
4. 応答内の 2 つの `<hx-partial>` により、対象行（`#user-row-{id}`）の更新と `<dialog>` の差し替え（閉じる動作）が同時に実行されます。

## 技術・htmx の補足

- **HTML 標準 `<dialog>` + Invoker Commands**: `commandfor="edit-dialog"` と `command="show-modal"` / `command="close"` を使うことで、独自 JavaScript なしでモーダル開閉を実現しています。
- **htmx v4 の `<hx-partial>`**: 1 回のレスポンスで複数箇所を同時に更新できる htmx v4 の要素です。対象行の更新と、空の `<dialog id="edit-dialog"></dialog>` への置き換え（クローズ）をまとめて行っています。
- **サンプルデータの保持**: 学習用のため `IndexModel` 内の静的 `List` に保持しています（実運用では DB 等へ置き換えます）。

## ファイル構成

- `Index.cshtml` / `Index.cshtml.cs`: 一覧画面、空の `<dialog>`、`OnGetEdit` / `OnPostEdit` ハンドラー
- `_UserRow.cshtml`: 一覧の 1 行（`id="user-row-{id}"`）
- `_EditDialog.cshtml`: ダイアログ内に表示する編集フォーム
- `_EditResult.cshtml`: 行更新とダイアログ閉じを同時に行う `<hx-partial>` 応答
