# `UploadBookAsync`

指定されたローカルのライブラリー（EPUB形式）ファイルをサーバーへアップロードし、ライブラリまたはプレイ領域に追加・インストールします。

---

## 📌 メソッド仕様

```csharp
public async Task<UploadBookResult> UploadBookAsync(string epubPath)
```

* **対応HTTPエンドポイント**: `POST /books/upload` (`multipart/form-data`)
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名     | 型       | 必須  | 説明                                                              |
| :--------- | :------- | :---: | :---------------------------------------------------------------- |
| `epubPath` | `string` |   ○   | アップロードする `.epub` ファイルのローカル絶対パスまたは相対パス |

---

## 📤 戻り値: `UploadBookResult`

| プロパティ | 型                    | 説明                                                          |
| :--------- | :-------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`     | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `UploadBookResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`              | 処理結果メッセージ                                            |

### 🔍 `UploadBookResponse` の構造

| プロパティ | 型        | 説明                                                       |
| :--------- | :-------- | :--------------------------------------------------------- |
| `Ok`       | `bool`    | アップロードおよび構造検証が成功したか (`true`)            |
| `Error`    | `string?` | エラーが発生した場合の詳細（サーバー側の検証失敗理由など） |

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

        string epubFilePath = @"C:\PochomData\custom_pochom.epub";

        // EPUBファイルをサーバーにアップロード
        UploadBookResult result = await client.UploadBookAsync(epubFilePath);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("専用EPUBのアップロードが正常に完了しました！");
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            string errorDetail = result.Response?.Error ?? result.Message;
            Console.WriteLine($"アップロードエラー: {errorDetail}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- 指定したファイルが存在しない場合（`File.Exists` が `false`）、リクエストを送信せずにエラーメッセージ（`EPUB file was not found.`）を即時返却します。
- サーバー側で `.epub` （ZIPアーカイブ）の内部検証が行われ、`EPUB/egg_data/` フォルダや必須のマスターファイル（`character_master.yaml`, `food_master.yaml`）が含まれているかがチェックされます。
- 内包データに既存セーブデータが含まれる場合は `data/play/` へ、それ以外の場合は `data/library/` へ自動分類して配置されます。
- ライブラリ本（data/library）は同じファイル名の EPUB をアップロードすると上書きされます。
- プレイ領域（data/play）は同じフォルダ名（BookId）が存在する場合、既存フォルダが削除され、新しい内容で再生成されます（旧セーブデータは失われます）。
- アップロードされた `.epub` ファイルは一時領域に保存され、検証・インストール処理が完了すると自動的に削除されます（サーバー上に元ファイルは残りません）。