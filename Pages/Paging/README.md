# ページング（Paging）

## 概要

全 23 件のユーザー一覧を 1 ページ 5 件ずつ表示し、「前へ」「次へ」やページ番号リンクでページ移動するサンプルです。部分更新とブラウザ URL・履歴の同期を両立しています。

## 処理の流れ

1. ページ番号リンク（`?pageNumber=2` など）をクリックすると、htmx が通常の遷移を横取りして `OnGet` へ非同期 GET を送信します。
2. サーバーは `Math.Clamp` でページ番号を範囲内に収め、該当 5 件を抽出して通常のページ HTML を返します。
3. htmx が応答から `#user-page` だけを抜き出して差し替え、ブラウザの URL と履歴も自動更新します。

## 技術・htmx の補足

- **`hx-boost:inherited="swap:outerHTML target:#user-page select:#user-page"`**: `#user-page` 内の標準 `<a>` リンクだけを AJAX 化し、部分更新にしています。外側にある「戻る」リンクには影響しません。
- **URL 同期とプログレッシブエンハンスメント**: 通常の `<a>` と `OnGet` で構成されているため、リロードやブラウザの戻る・進むに対応し、JavaScript 無効環境でもそのまま動きます。
- **パラメーター名 `pageNumber`**: Razor Pages では `page` がルーティング用の予約名として扱われるため、`pageNumber` を使用しています。
- **`aria-current="page"`**: 現在表示中のページ番号に付与し、支援技術へ現在位置を伝えています。

## ファイル構成

- `Index.cshtml` / `Index.cshtml.cs`: ページング一覧画面と `OnGet(int pageNumber = 1)` ハンドラー
