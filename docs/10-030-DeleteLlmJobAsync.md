# `DeleteLlmJobAsync`

サーバーメモリ上に保持されている指定した非同期LLM（生成AI）ジョブのデータおよび実行結果を明示的に削除・破棄します。

---

## 📌 メソッド仕様

```csharp
public async Task<DeleteLlmJobResult> DeleteLlmJobAsync(string jobId)
```

* **対応HTTPエンドポイント**: `DELETE /external/llm/jobs/{job_id}`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名  | 型       | 必須  | 説明                                                   |
| :------ | :------- | :---: | :----------------------------------------------------- |
| `jobId` | `string` |   ○   | `CreateLlmJobAsync` 実行時に発行・受領したジョブ識別ID |

---

## 📤 戻り値: `DeleteLlmJobResult`

| プロパティ | 型                      | 説明                                                             |
| :--------- | :---------------------- | :--------------------------------------------------------------- |
| `State`    | `ConnectionState`       | 接続状態 (`Ready`, `NotRunning`, `Error`)                        |
| `Response` | `DeleteLlmJobResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ）    |
| `Message`  | `string`                | 処理結果メッセージ（成功時は `"Successfully deleted LLM job."`） |

### 🔍 `DeleteLlmJobResponse` の構造

| プロパティ | 型       | 説明                                              |
| :--------- | :------- | :------------------------------------------------ |
| `Ok`       | `bool`   | ジョブの破棄・削除処理が成功したかどうか (`true`) |
| `JobId`    | `string` | 削除対象となったジョブのID                        |
| `Error`    | `string` | 削除失敗時のエラーメッセージ                      |

---

## 💻 コード例

LLMジョブの発行、進行確認、結果取得、および後始末（削除）までの一連の流れです。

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

        // 1. LLMジョブの発行
        var createResult = await client.CreateLlmJobAsync("ポチョム菌の今日のひとことを教えて！");
        if (createResult.State != ConnectionState.Ready || createResult.Response?.Ok != true)
        {
            Console.WriteLine("ジョブ作成に失敗しました。");
            return;
        }

        string jobId = createResult.Response.JobId;

        // 2. ジョブ完了の待機と結果取得
        while (true)
        {
            await Task.Delay(1000);
            var jobStatus = await client.GetLlmJobAsync(jobId);

            if (jobStatus.Response?.Status == "completed")
            {
                Console.WriteLine("【生成結果】");
                Console.WriteLine(jobStatus.Response.Content);
                break;
            }
            else if (jobStatus.Response?.Status == "failed")
            {
                Console.WriteLine($"生成エラー: {jobStatus.Response.Error}");
                break;
            }
        }

        // 3. 使用済みジョブデータの削除・クリーンアップ
        DeleteLlmJobResult deleteResult = await client.DeleteLlmJobAsync(jobId);

        if (deleteResult.State == ConnectionState.Ready && deleteResult.Response?.Ok == true)
        {
            Console.WriteLine($"ジョブ [{jobId}] をサーバー上から削除・解放しました。");
        }
        else
        {
            Console.WriteLine($"ジョブ削除に失敗しました: {deleteResult.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- **メモリ管理とリソース解放**:
  - サーバー側（FastAPI）は、発行されたLLMジョブのステータスや生成テキスト結果を内部辞書（`_jobs`）に保持し続けています。
  - ジョブ生成結果を `GetLlmJobAsync()` で取得完了した後は、サーバー側のメモリ圧迫を防ぐため本メソッドを呼び出してジョブを削除することが推奨されます。
- `jobId` に空文字や Null を指定した場合は、通信を行わずに即座にエラー結果（`LlmJobIdIsBlank`）が返却されます。
- ジョブ削除後は生成結果（Content）も完全に破棄されるため、必要な場合は事前に保存しておいてください。
- ジョブを削除しない場合、サーバー内部の `_jobs` に結果が残り続けるため、長時間運用ではメモリ使用量が増加します。