# 並び替え（Sorting）

## 概要

テーブルの列見出し（ID・氏名・メールアドレス・権限）をクリックして一覧を並び替えるサンプルです。同じ列を再クリックすると昇順・降順が切り替わり、別の列をクリックすると昇順で並び替えます。

## 処理の流れ

1. 列見出しのリンク（`?sortBy=email&sortDir=asc` など）をクリックすると、`hx-boost` により `OnGet` へ非同期 GET を送信します。
2. サーバーは `sortBy` と `sortDir` を許可された値へ正規化し、LINQ で並び替え（同値は `Id` 昇順で安定ソート）を行って通常のページ HTML を返します。
3. htmx が `#user-list` だけを抜き出して差し替え、ブラウザの URL と履歴も更新します。

## 技術・htmx の補足

- **`hx-boost:inherited="swap:outerHTML target:#user-list select:#user-list"`**: 列見出しの標準 `<a>` リンクを部分更新化しつつ、リロードや戻る・進むにも対応させています。
- **HTML / ARIA の `aria-sort`**: 現在並び替え中の `<th>` にだけ `aria-sort="ascending"` / `"descending"` を設定し、視覚的な `▲` / `▼` 表示とあわせて並び替え状態を明示しています。
- **`Url.Page()` による次状態のリンク生成**: 現在の並び順から次の `sortDir` をサーバー側で計算し、リンク先のクエリ文字列を生成しています。

## ファイル構成

- `Index.cshtml` / `Index.cshtml.cs`: 並び替え一覧画面と `OnGet(string? sortBy, string? sortDir)` ハンドラー
