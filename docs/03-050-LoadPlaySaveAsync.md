# `LoadPlaySaveAsync`

指定したセーブデータ（プレイ領域）をアクティブな状態としてサーバーに読み込み（ロード）します。

---

## 📌 メソッド仕様

```csharp
public async Task<LoadPlaySaveResult> LoadPlaySaveAsync(string savePath)
```

* **対応HTTPエンドポイント**: `POST /play/load`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名     | 型       | 必須  | 説明                                                                                                                      |
| :--------- | :------- | :---: | :------------------------------------------------------------------------------------------------------------------------ |
| `savePath` | `string` |   ○   | ロード対象となるセーブデータのサーバー上での参照パス（例: `"data/play/pichom_20260518_001"` や `BookSaveInfo.Path` の値） |

---

## 📤 戻り値: `LoadPlaySaveResult`

| プロパティ | 型                      | 説明                                                          |
| :--------- | :---------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`       | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `LoadPlaySaveResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                | 処理結果メッセージ                                            |

### 🔍 `LoadPlaySaveResponse` の構造

| プロパティ | 型     | 説明                                                              |
| :--------- | :----- | :---------------------------------------------------------------- |
| `Ok`       | `bool` | セーブデータのロードおよびアクティブ化が成功したかどうか (`true`) |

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

        // 例: GetBookSavesAsync() や CreateBookSaveAsync() から得られたセーブデータパス
        string savePath = "data/play/pichom_20261017_001";

        // セーブデータをアクティブ化してロード
        LoadPlaySaveResult result = await client.LoadPlaySaveAsync(savePath);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("セーブデータのロードに成功しました！");

            // ロード完了後、ポチョム菌のステータスを取得
            var stateResult = await client.GetStateAsync();
            if (stateResult.State == ConnectionState.Ready && stateResult.Status != null)
            {
                Console.WriteLine($"現在のポチョム菌: {stateResult.Status.Name}");
            }
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"ロードエラー: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- 指定した `savePath` が存在しない場合や不正なパスの場合、サーバー側から HTTP 404 / 400 エラーが返されます。
- セーブデータが正常にロードされると、サーバー設定（`config.yaml`）の `play.save_path` が更新され、LifeCore 内で対象データのステータス（バイタリティ・感情・プロンプト・目次情報等）が有効化されます。
- `CreateBookSaveAsync()` で新規セーブデータを作成した直後や、タイトルのセーブデータ選択画面から続きをプレイする際に実行します。
- 新しいセーブデータをロードすると、以前アクティブだったセーブデータは自動的に非アクティブになります。
- 本APIはセーブデータの内容を変更せず、読み込み（アクティブ化）のみを行います。