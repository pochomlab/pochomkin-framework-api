# `SleepAsync`

ポチョム菌を睡眠状態（すいみんモード）にするアクション（睡眠処理）を実行します。

---

## 📌 メソッド仕様

```csharp
public Task<ExternalActionResult> SleepAsync()
```

* **対応HTTPエンドポイント**: `POST /external/action/sleep`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし（`PochomkinClient` インスタンス生成時に渡した `AppId` が自動的にリクエストへ設定されます）

---

## 📤 戻り値: `ExternalActionResult`

| プロパティ | 型                        | 説明                                                            |
| :--------- | :------------------------ | :-------------------------------------------------------------- |
| `State`    | `ConnectionState`         | 接続状態 (`Ready`, `NotRunning`, `Error`)                       |
| `Response` | `ExternalActionResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ）   |
| `Message`  | `string`                  | 処理結果メッセージ（成功時は `"Sleep processing successful."`） |

### 🔍 `ExternalActionResponse` の構造

| プロパティ | 型     | 説明                                            |
| :--------- | :----- | :---------------------------------------------- |
| `Ok`       | `bool` | 睡眠アクションの受領が成功したかどうか (`true`) |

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

        // 睡眠アクションの実行
        ExternalActionResult result = await client.SleepAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("ポチョム菌が眠りにつきました！");
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"睡眠アクション失敗: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります（未準備の場合は `ok = false` が返されます）。
- 呼び出すと、ポチョム菌の動作状態（`state`）が `"sleep"` に切り替わり、画面上の画像も睡眠ポーズ（`sleeping`）に切り替わります。
- 睡眠状態の間、サーバーのバックグラウンド処理（`sleep_tick`）により以下のようにステータスが推移します:
  - スタミナ（`stamina`）とアクティビティ（`activity`）が徐々に回復
  - ストレス（`stress`）が軽減
  - 満腹度（`fullness`）が緩やかに減少
- 睡眠状態から起こして通常の活動状態に戻すには、対となる **`WakeupAsync()`** を呼び出します。