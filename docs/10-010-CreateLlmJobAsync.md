# `CreateLlmJobAsync`

ポチョム菌のバックエンド側で設定されている生成AI（ローカルLLMまたはクラウド型Gemini API）に対して、テキスト生成タスクを非同期ジョブとして発行します。

---

## 📌 メソッド仕様

```csharp
public async Task<CreateLlmJobResult> CreateLlmJobAsync(string prompt)
```

* **対応HTTPエンドポイント**: `POST /external/llm/jobs`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名   | 型       | 必須  | 説明                                 |
| :------- | :------- | :---: | :----------------------------------- |
| `prompt` | `string` |   ○   | 生成AIに渡す指示・プロンプトテキスト |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が自動的にリクエストへ設定されます。

---

## 📤 戻り値: `CreateLlmJobResult`

| プロパティ | 型                      | 説明                                                             |
| :--------- | :---------------------- | :--------------------------------------------------------------- |
| `State`    | `ConnectionState`       | 接続状態 (`Ready`, `NotRunning`, `Error`)                        |
| `Response` | `CreateLlmJobResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ）    |
| `Message`  | `string`                | 処理結果メッセージ（成功時は `"Successfully created LLM job."`） |

### 🔍 `CreateLlmJobResponse` の構造

| プロパティ | 型       | 説明                                                      |
| :--------- | :------- | :-------------------------------------------------------- |
| `Ok`       | `bool`   | ジョブの受け付け・キュー登録が成功したかどうか (`true`)   |
| `JobId`    | `string` | 発行された非同期ジョブのユニークID（例: `"a1b2c3d4..."`） |
| `Status`   | `string` | ジョブの初期ステータス（通常は `"queued"`）               |
| `Error`    | `string` | 受入失敗時のエラーメッセージ                              |

---

## 💻 コード例

`CreateLlmJobAsync` でジョブを発行後、対となる **`GetLlmJobAsync`** で完了までポーリング（定期確認）し、結果を取得して最後に **`DeleteLlmJobAsync`** でジョブを破棄する標準的な実装パターンです。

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
        string appId = "my-app";
        using var client = new PochomkinClient("http://localhost:8000", appId);

        string prompt = "ポチョム菌が冒険に出かける短編エピソードを100文字程度で考えてください。";

        Console.WriteLine("LLM生成ジョブを発行中...");

        // 1. LLMジョブの発行
        CreateLlmJobResult createResult = await client.CreateLlmJobAsync(prompt);

        if (createResult.State != ConnectionState.Ready || createResult.Response?.Ok != true)
        {
            Console.WriteLine($"ジョブ作成失敗: {createResult.Message} / Error: {createResult.Response?.Error}");
            return;
        }

        string jobId = createResult.Response.JobId;
        Console.WriteLine($"ジョブを受け付けました。Job ID: {jobId}");

        // 2. 生成完了までポーリング監視（最大30秒間）
        string generatedContent = "";
        for (int i = 0; i < 30; i++)
        {
            await Task.Delay(1000); // 1秒待機

            GetLlmJobResult statusResult = await client.GetLlmJobAsync(jobId);

            if (statusResult.Response?.Ok == true)
            {
                string status = statusResult.Response.Status; // "queued", "running", "completed", "failed"

                if (status == "completed")
                {
                    generatedContent = statusResult.Response.Content;
                    Console.WriteLine("\n--- 生成結果 ---");
                    Console.WriteLine(generatedContent);
                    break;
                }
                else if (status == "failed")
                {
                    Console.WriteLine($"LLM生成エラー: {statusResult.Response.Error}");
                    break;
                }
                else
                {
                    Console.Write("."); // 生成実行中
                }
            }
        }

        // 3. 完了後、サーバー上のジョブ情報を削除・クリーンアップ
        await client.DeleteLlmJobAsync(jobId);
    }
}
```

---

## ⚠️ 注意事項・備考
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります。
- **非同期実行モデル**:
  - LLMの応答生成は数秒〜数分かかる場合があるため、本APIは即座にレスポンスを返さず `job_id` のみを返却し、バックグラウンドタスク（`BackgroundTasks`）で非同期処理されます。
  - 結果の取得には **`GetLlmJobAsync(jobId)`** を定期的に呼び出して `Status` が `"completed"` になるのを確認してください。
- **生成AIのモード設定**:
  - サーバー側の設定（`config.yaml` または Web UI の Settings 画面）で `generative_ai.mode` が `"local_llm"`（Ollama）または `"cloud_ai"`（Gemini）に設定されている必要があります。モードが `"none"` の場合はステータスが `"failed"` となります。
- 生成AIの種類によってはプロンプト長に内部制限がある場合があります（Gemini API / ローカルLLM）。長文プロンプトを使用する際はご注意ください。
- 生成AIの設定は `data/config.yaml` の `generative_ai` セクション、または Web UI の Settings 画面から変更できます。