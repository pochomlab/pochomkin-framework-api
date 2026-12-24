# `CreateBookSaveAsync`

指定したライブラリ本（EPUB）をもとに、新しい育成を開始するためのセーブデータ（プレイ領域）を作成・初期化します。

---

## 📌 メソッド仕様

```csharp
public async Task<CreateBookSaveResult> CreateBookSaveAsync(string bookId, string name)
```

* **対応HTTPエンドポイント**: `POST /books/saves`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名   | 型       | 必須  | 説明                                                         |
| :------- | :------- | :---: | :----------------------------------------------------------- |
| `bookId` | `string` |   ○   | 元となるライブラリ本の識別子（例: `"pichom"`）               |
| `name`   | `string` |   ○   | ポチョム菌（キャラクター）の初期登録名（例: `"ピーチョム"`） |

---

## 📤 戻り値: `CreateBookSaveResult`

| プロパティ | 型                        | 説明                                                          |
| :--------- | :------------------------ | :------------------------------------------------------------ |
| `State`    | `ConnectionState`         | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `CreateBookSaveResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                  | 処理結果メッセージ                                            |

### 🔍 `CreateBookSaveResponse` の構造

| プロパティ | 型             | 説明                                      |
| :--------- | :------------- | :---------------------------------------- |
| `Ok`       | `bool`         | 通信・作成処理が成功したかどうか (`true`) |
| `Save`     | `BookSaveInfo` | 作成されたセーブデータの詳細情報          |

### 🔍 `BookSaveInfo` の構造

| プロパティ | 型       | 説明                                                            |
| :--------- | :------- | :-------------------------------------------------------------- |
| `Filename` | `string` | 作成されたセーブデータフォルダ名（例: `"pichom_20260518_001"`） |
| `Path`     | `string` | サーバー上でのデータ参照パス                                    |
| `Name`     | `string` | 設定されたポチョム菌の名前                                      |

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

        string bookId = "pichom";
        string characterName = "ピーチョム";

        // 新規セーブデータの作成
        CreateBookSaveResult result = await client.CreateBookSaveAsync(bookId, characterName);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            var saveInfo = result.Response.Save;
            Console.WriteLine($"セーブデータ作成完了！");
            Console.WriteLine($"- 名前: {saveInfo.Name}");
            Console.WriteLine($"- フォルダ名: {saveInfo.Filename}");
            Console.WriteLine($"- セーブパス: {saveInfo.Path}");
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"作成エラー: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- `bookId` には `GetLibraryBooksAsync()` で取得した `BookId` を渡します。
- 本APIを発行すると、サーバーの `data/library/` にある EPUB が `data/play/` フォルダへ展開され、タイムスタンプと連番が付与された固有のプレイ領域が自動生成されます。
- セーブデータが作成された段階ではまだそのデータはロード（アクティブ化）されていません。実際にポチョム菌のお世話を開始するには、続けて `LoadPlaySaveAsync(savePath)` を呼び出してセーブデータをロードします。
- 本APIは既存のセーブデータを上書きせず、毎回新しいプレイ領域を生成します（複数の育成データを並行して保持できます）。