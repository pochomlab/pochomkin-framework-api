# `EatAsync`

外部アプリケーションからポチョム菌に食事を与えるアクション（食事処理）を開始します。

---

## 📌 メソッド仕様

```csharp
public Task<ExternalActionResult> EatAsync(
    string label,
    int eatCount,
    double fullnessRecoveryMin,
    double fullnessRecoveryMax
)
```

* **対応HTTPエンドポイント**: `POST /external/action/eat`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名                | 型       | 必須  | 説明                                                            |
| :-------------------- | :------- | :---: | :-------------------------------------------------------------- |
| `label`               | `string` |   ○   | 食事の表示名 / ラベル（例: `"特製きのこ"`）                     |
| `eatCount`            | `int`    |   ○   | 食事アクションを行う回数（1以上の整数、お世話の継続ティック数） |
| `fullnessRecoveryMin` | `double` |   ○   | 1回（1ティック）あたりの満腹度回復量の最小値                    |
| `fullnessRecoveryMax` | `double` |   ○   | 1回（1ティック）あたりの満腹度回復量の最大値                    |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が自動的にリクエストへ設定されます。

---

## 📤 戻り値: `ExternalActionResult`

| プロパティ | 型                        | 説明                                                           |
| :--------- | :------------------------ | :------------------------------------------------------------- |
| `State`    | `ConnectionState`         | 接続状態 (`Ready`, `NotRunning`, `Error`)                      |
| `Response` | `ExternalActionResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ）  |
| `Message`  | `string`                  | 処理結果メッセージ（成功時は `"Meal processing successful."`） |

### 🔍 `ExternalActionResponse` の構造

| プロパティ | 型     | 説明                                                  |
| :--------- | :----- | :---------------------------------------------------- |
| `Ok`       | `bool` | 食事アクションの受領・開始が成功したかどうか (`true`) |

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

        string foodLabel = "回復キノコ";
        int eatCount = 5;               // 5回に分けて食べる
        double minRecovery = 2.0;       // 1回あたり最小+2.0回復
        double maxRecovery = 5.0;       // 1回あたり最大+5.0回復

        // 食事アクションの実行
        ExternalActionResult result = await client.EatAsync(
            foodLabel,
            eatCount,
            minRecovery,
            maxRecovery
        );

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine($"ポチョム菌に「{foodLabel}」を与えました！");
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"食事アクション失敗: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります（未準備の場合は `ok = false` が返されます）。
- 本APIを呼び出すと、ポチョム菌の動作状態（`state`）が `"eat"` に変化し、ポーズ画像が食事ポーズ（`eating`）に切り替わります。
- サーバーのバックグラウンド処理（`eat_tick`）により、`eatCount` 回数分のティックにわたって以下が定期実行されます:
  - 満腹度が `fullnessRecoveryMin` ～ `fullnessRecoveryMax` の範囲でランダム回復
  - 指定回数完了後、動作状態は自動的に `"wakeup"`（通常状態）に戻ります。
- 食事アクションで変化する標準パラメータは満腹度（fullness）のみです。スタミナや信頼度など他の標準パラメータは変化しません。