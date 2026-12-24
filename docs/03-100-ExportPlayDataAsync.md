# `ExportPlayDataAsync`

現在ロードされているセーブデータ（プレイ領域）から、ライブラリー（EPUB形式）ファイル（各種マスターデータ、画像アセットを含む）を書き出してサーバー上に保存します。

## 📌 メソッド仕様

```csharp
public async Task<ExportCurrentEpubResult> ExportPlayDataAsync()
```
* **対応HTTPエンドポイント** : `POST /epub/export`
* **非同期通信** : 対応 (`async / await`)

---

## 📥 パラメータ（引数）
なし


## 📤 戻り値: ExportPlayDataResult

| プロパティ | 型                      | 説明                                                          |
| ---------- | ----------------------- | ------------------------------------------------------------- |
| State      | ConnectionState         | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| Response   | ExportPlayDataResponse? | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| Message    | string                  | 処理結果メッセージ                                            |

### 🔍 ExportPlayDataResponse の構造

| プロパティ  | 型     | 説明                                                                                |
| ----------- | ------ | ----------------------------------------------------------------------------------- |
| Ok          | bool   | EPUBの書き出しが成功したかどうか (`true`)                                           |
| Filename    | string | 書き出されたEPUBファイル名（例: `"pichom_20261114_001.epub"`）                      |
| DownloadUrl | string | ダウンロード用エンドポイントURL（例: `"/epub/downloads/pichom_20261114_001.epub"`） |
| OutputPath  | string | サーバー上での保存パス（例: `"data/tmp/download/pichom_20261114_001.epub"`）        |

---

## 💻 コード例

```csharp
using System;
using System.Threading.Tasks;
using PochomLab.PochomkinFrameworkApi;
using PochomLab.PochomkinFrameworkApi.Definitions;
using PochomLab.PochomkinFrameworkApi.Messages;

class Program
{
    static async Task Main(string[] args)
    {
        string appId = "my-app";
        using var client = new PochomkinClient("http://localhost:8000", appId);

        Console.WriteLine("現在のプレイデータをEPUBに書き出し中...");

        // EPUBの書き出し実行
        ExportPlayDataResult result = await client.ExportPlayDataAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            var res = result.Response;
            Console.WriteLine("EPUBの書き出しが完了しました！");
            Console.WriteLine(\$"- ファイル名: {res.Filename}");
            Console.WriteLine(\$"- ダウンロードURL: {res.DownloadUrl}");
            Console.WriteLine(\$"- サーバー保存パス: {res.OutputPath}");
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine(\$"EPUB書き出しエラー: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
* **セーブデータロードの必須化**: 本APIを実行するには、事前に `LoadPlaySaveAsync()` や `CreateBookSaveAsync()` でセーブデータ（プレイ領域）がアクティブにロードされている必要があります（未ロード時は `404 Not Found` またはエラー応答となります）。
* **内包されるデータ構造**: 書き出される EPUB には、本ページの画像（`XHTML` / `PNG`）に加えて、以下の育成データが完全な形で格納されます。
  * `EPUB/egg_data/`: 背景画像、スプライト画像、ポーズ画像群、各種マスターYAML (`character_master.yaml` / `food_master.yaml`) 
  * `EPUB/save_data/`: `book_toc.yaml`, `save.yaml`, `prompt_chat.md` 等のプレイ状態
* **再インポート互換性**: 出力された EPUB ファイルは、`UploadBookAsync()` を呼び出してサーバーへ再アップロード（セーブデータの復元・移行）が可能です。
* **出力ディレクトリ**: サーバーの動作モード（Webモード / Coreモード）に応じて、動的に解決されたダウンロード用ディレクトリ（`data/tmp/download/`）内に生成されます。
