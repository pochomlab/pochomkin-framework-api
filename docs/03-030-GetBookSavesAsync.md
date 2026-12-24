# `GetBookSavesAsync`

サーバー上に保存されている既存のセーブデータ（プレイ領域）の一覧を取得します。

---

## 📌 メソッド仕様

```csharp
public async Task<GetBookSavesResult> GetBookSavesAsync(string? bookId = null)
```

* **対応HTTPエンドポイント**: `GET /books/saves`（`bookId` 指定時は `GET /books/saves?book_id={bookId}`）
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名   | 型        | 必須  | 説明                                                                                                                                    |
| :------- | :-------- | :---: | :-------------------------------------------------------------------------------------------------------------------------------------- |
| `bookId` | `string?` |  －   | 絞り込み対象のライブラリ本識別子（指定した場合、その本から作成されたセーブデータのみ取得。`null` や空文字の場合は全セーブデータを取得） |

---

## 📤 戻り値: `GetBookSavesResult`

| プロパティ | 型                      | 説明                                                          |
| :--------- | :---------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`       | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `GetBookSavesResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                | 処理結果メッセージ                                            |

### 🔍 `GetBookSavesResponse` の構造

| プロパティ | 型                   | 説明                                  |
| :--------- | :------------------- | :------------------------------------ |
| `Ok`       | `bool`               | 通信・処理が成功したかどうか (`true`) |
| `Saves`    | `List<BookSaveInfo>` | 取得されたセーブデータ情報のリスト    |

### 🔍 `BookSaveInfo` の構造

| プロパティ | 型       | 説明                                                                  |
| :--------- | :------- | :-------------------------------------------------------------------- |
| `Filename` | `string` | セーブフォルダ名（例: `"pichom_20260518_001"`）                       |
| `Path`     | `string` | サーバー上での相対データパス（例: `"data/play/pichom_20260518_001"`） |
| `Name`     | `string` | 登録されているポチョム菌の名前                                        |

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

        // 全セーブデータの一覧を取得（特定のEPUBに絞る場合は "pichom" 等を指定）
        GetBookSavesResult result = await client.GetBookSavesAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine($"セーブデータ件数: {result.Response.Saves.Count}");

            foreach (var save in result.Response.Saves)
            {
                Console.WriteLine($"- 名前: {save.Name} (フォルダ: {save.Filename}, パス: {save.Path})");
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
- サーバーの `data/play/` フォルダ配下に存在する有効なセーブデータを走査して一覧を返します。
- 取得した `BookSaveInfo.Path` の値は、続きからプレイを再開するために **`LoadPlaySaveAsync(savePath)`** へ渡すパラメータとして使用します。
- 本APIはセーブデータのロード状態に依存せず、FastAPI が起動していれば常に全プレイ領域の一覧を取得できます。