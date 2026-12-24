# `WakeupAsync`

ポチョム菌を睡眠状態（すいみんモード）から起床・活動状態（通常モード）に復帰させるアクション（起床処理）を実行します。

---

## 📌 メソッド仕様

```csharp
public Task<ExternalActionResult> WakeupAsync()
```

* **対応HTTPエンドポイント**: `POST /external/action/wakeup`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし（`PochomkinClient` インスタンス生成時に渡した `AppId` が自動的にリクエストへ設定されます）

---

## 📤 戻り値: `ExternalActionResult`

| プロパティ | 型                        | 説明                                                              |
| :--------- | :------------------------ | :---------------------------------------------------------------- |
| `State`    | `ConnectionState`         | 接続状態 (`Ready`, `NotRunning`, `Error`)                         |
| `Response` | `ExternalActionResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ）     |
| `Message`  | `string`                  | 処理結果メッセージ（成功時は `"Wake-up processing successful."`） |

### 🔍 `ExternalActionResponse` の構造

| プロパティ | 型     | 説明                                            |
| :--------- | :----- | :---------------------------------------------- |
| `Ok`       | `bool` | 起床アクションの受領が成功したかどうか (`true`) |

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
        string appId = "my-app";
        using var client = new PochomkinClient("http://localhost:8000", appId);

        // 起床アクションの実行
        ExternalActionResult result = await client.WakeupAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("ポチョム菌が目を覚ましました！");
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"起床アクション失敗: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります（未準備の場合は `ok = false` が返されます）。
- 実行すると、ポチョム菌の動作状態（`state`）が `"sleep"` から `"wakeup"` へと復帰し、通常のリアルタイム更新（スタミナや満腹度の時間経過減少など）が再開されます。
- 気分（`mood`）が `"sleepy"` に設定されていた場合は、自動的に `"normal"`（通常）へリセットされます。
- `SleepAsync()` で眠らせたポチョム菌を起こす際や、プレイヤーがお世話画面を開いたタイミングで呼び出します。