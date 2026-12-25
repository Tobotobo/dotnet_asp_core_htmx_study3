# 検索（Search）

## 概要

キーワードでユーザーを絞り込み、テーブルの行（`<tbody>`）だけを部分更新するサンプルです。初回表示時のデータ読み込みも htmx で統一しています。

## 処理の流れ

1. ページ読み込み時（`load`）と検索ボタン押下時（`submit`）に、`OnGetSearch` ハンドラーへ GET 送信します。
2. サーバーは氏名・メールアドレス・権限のいずれかに部分一致するユーザーを抽出し、`_UserList.cshtml` を返します。
3. 返却された `<tr>` 群が `hx-target="#user-list"`（`<tbody>` の中身）へ差し込まれます。

## 技術・htmx の補足

- **`hx-trigger="submit, load"`**: 検索実行だけでなく初期表示時にも同じハンドラーを呼び出すことで、一覧取得の経路を 1 つに揃えています。
- **部分ビューによる行差し替え**: `OnGetSearch` が `<tr>` だけを返す部分ビュー（`_UserList.cshtml`）を返し、`hx-swap` の既定値（`innerHTML`）で `<tbody>` の中身だけを更新します。
- **`<form>` に対する `hx-get`**: フォーム要素に `hx-get` を付けると、内部の入力項目（`keyword`）が自動的にクエリ文字列として送信されます。

## ファイル構成

- `Index.cshtml` / `Index.cshtml.cs`: 検索フォーム・テーブル枠と `OnGetSearch` ハンドラー
- `_UserList.cshtml`: 検索結果の `<tr>` 群を描画する部分ビュー
