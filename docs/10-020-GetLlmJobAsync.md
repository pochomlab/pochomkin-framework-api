# `GetLlmJobAsync`

`CreateLlmJobAsync` で発行した非同期生成AI（LLM）ジョブの処理状況（ステータス）および生成されたテキスト結果を取得します。

---

## 📌 メソッド仕様

```csharp
public async Task<GetLlmJobResult> GetLlmJobAsync(string jobId)
```

* **対応HTTPエンドポイント**: `GET /external/llm/jobs/{job_id}`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名  | 型       | 必須  | 説明                                               |
| :------ | :------- | :---: | :------------------------------------------------- |
| `jobId` | `string` |   ○   | `CreateLlmJobAsync` 実行時に返却されたジョブ識別ID |

---

## 📤 戻り値: `GetLlmJobResult`

| プロパティ | 型                   | 説明                                                               |
| :--------- | :------------------- | :----------------------------------------------------------------- |
| `State`    | `ConnectionState`    | 接続状態 (`Ready`, `NotRunning`, `Error`)                          |
| `Response` | `GetLlmJobResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ）      |
| `Message`  | `string`             | 処理結果メッセージ（成功時は `"Successfully retrieved LLM job."`） |

### 🔍 `GetLlmJobResponse` の構造

| プロパティ | 型       | 説明                                                                              |
| :--------- | :------- | :-------------------------------------------------------------------------------- |
| `Ok`       | `bool`   | ジョブ情報の取得が成功したかどうか (`true`)                                       |
| `JobId`    | `string` | 対象ジョブのID                                                                    |
| `Status`   | `string` | ジョブの現在の進行ステータス (`"queued"`, `"running"`, `"completed"`, `"failed"`) |
| `Content`  | `string` | 生成AIによって出力されたテキスト本文（`Status == "completed"` 時に入力されます）  |
| `Error`    | `string` | エラーが発生した場合のエラーメッセージ（`Status == "failed"` 時）                 |

---

## 💻 コード例

ジョブ発行後、完了までポーリング（定期確認）してテキストを取得するパターンです。

```csharp
using System;
using System.Threading.Tasks;
using PochomLab.PochomkinApi;
using PochomLab.PochomkinApi.Definitions;

class Program
{
    static async Task Main(string[] args)
    {
        string appId = "my-app";
        using var client = new PochomkinClient("http://localhost:8000", appId);

        // 例: 事前に発行された Job ID
        string jobId = "a1b2c3d4e5f6..."; 

        Console.WriteLine($"ジョブ {jobId} の状態を確認中...");

        // ジョブステータスの確認
        GetLlmJobResult result = await client.GetLlmJobAsync(jobId);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            var response = result.Response;
            Console.WriteLine($"Status: {response.Status}");

            switch (response.Status)
            {
                case "completed":
                    Console.WriteLine("\n--- 生成完了 ---");
                    Console.WriteLine(response.Content);
                    break;

                case "failed":
                    Console.WriteLine($"生成エラー: {response.Error}");
                    break;

                case "queued":
                    Console.WriteLine("処理待ち（キュー追加済み）です...");
                    break;

                case "running":
                    Console.WriteLine("生成処理を実行中です...");
                    break;
            }
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"取得失敗: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- **ポーリング（定期実行）の推奨**:
  - 生成AIの処理には数秒程度の時間を要するため、`Status` が `"completed"` または `"failed"` になるまで `Task.Delay(1000)` 等を挟んで定期的に本APIを実行します。
- **メモリ解放の推奨**:
  - 生成完了テキストを受け取った後は、不要になったジョブ情報をサーバー上から削除するため **`DeleteLlmJobAsync(jobId)`** を呼ぶことが推奨されます。
- 存在しない `jobId` を指定した場合、サーバーは 404 を返し、`State == Error` となります。
- 生成AIモードが `none` の場合、ジョブは `"failed"` 状態となり、`Error` に理由が返されます。