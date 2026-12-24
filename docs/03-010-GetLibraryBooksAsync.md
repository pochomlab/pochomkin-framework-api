# `GetLibraryBooksAsync`

AIポチョム菌サーバーに登録されているライブラリ本（専用EPUBデータ）の一覧を取得します。

---

## 📌 メソッド仕様

```csharp
public async Task<GetLibraryBooksResult> GetLibraryBooksAsync()
```

* **対応HTTPエンドポイント**: `GET /books`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし

---

## 📤 戻り値: `GetLibraryBooksResult`

| プロパティ | 型                         | 説明                                                          |
| :--------- | :------------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`          | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `GetLibraryBooksResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                   | 処理結果メッセージ                                            |

### 🔍 `GetLibraryBooksResponse` の構造

| プロパティ | 型                      | 説明                                     |
| :--------- | :---------------------- | :--------------------------------------- |
| `Ok`       | `bool`                  | 通信・処理が成功したかどうか (`true`)    |
| `Books`    | `List<LibraryBookInfo>` | ライブラリに登録されているEPUB本のリスト |

### 🔍 `LibraryBookInfo` の構造

| プロパティ | 型       | 説明                                                     |
| :--------- | :------- | :------------------------------------------------------- |
| `BookId`   | `string` | 本の識別子（ファイル名の拡張子除外部分。例: `"pichom"`） |
| `Filename` | `string` | EPUBファイル名（例: `"pichom.epub"`）                    |
| `Path`     | `string` | サーバー上での相対パス（`"data/library/pichom.epub"`）   |

---

## 💻 コード例

```csharp
using System;
using System.Threading.Tasks;
using PochomLab.PochomkinApi;
using PochomLab.PochomkinApi.Definitions;
using PochomLab.PochomkinApi.Messages;

class Program
{
    static async Task Main(string[] args)
    {
        using var client = new PochomkinClient("http://localhost:8000", "my-app");

        // ライブラリ本の一覧を取得
        GetLibraryBooksResult result = await client.GetLibraryBooksAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine($"登録本数: {result.Response.Books.Count}");

            foreach (var book in result.Response.Books)
            {
                Console.WriteLine($"- ID: {book.BookId} (ファイル: {book.Filename})");
            }
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"エラー: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- サーバー内の `data/library/` 領域に格納されているライブラリー（EPUB形式）ファイル群を取得します。
- 新しくポチョム菌の育成（セーブデータ）を開始する際に、元となるライブラリーの `BookId` を指定・選択するための情報を得る目的で使用されます。
- 本APIはセーブデータのロード状態に依存せず、FastAPI が起動していれば常にライブラリ一覧を取得できます。