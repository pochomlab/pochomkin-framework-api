# `GetStateAsync`

現在アクティブになっているポチョム菌の基本ステータス（バイタリティ・感情・成長状態・システム状態）を取得します。

---

## 📌 メソッド仕様

```csharp
public async Task<GetStateResult> GetStateAsync()
```

* **対応HTTPエンドポイント**: `GET /state`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし

---

## 📤 戻り値: `GetStateResult`

| プロパティ | 型                  | 説明                                                          |
| :--------- | :------------------ | :------------------------------------------------------------ |
| `State`    | `ConnectionState`   | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `GetStateResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`            | 処理結果メッセージ                                            |

### 🔍 `GetStateResponse` の構造

| プロパティ    | 型               | 説明                                               |
| :------------ | :--------------- | :------------------------------------------------- |
| `Ok`          | `bool`           | 通信・処理が成功したかどうか (`true`)              |
| `Loaded`      | `bool`           | セーブデータがアクティブにロードされているかどうか |
| `Status`      | `StandardStatus` | 基本ステータス情報                                 |
| `Temperature` | `string`         | CPU/システム温度情報（ラズパイ稼働時など）         |

### 🔍 サブモデルの構造

#### `StandardStatus`

| プロパティ     | 型               | 説明                                           |
| :------------- | :--------------- | :--------------------------------------------- |
| `Name`         | `string`         | ポチョム菌の名前                               |
| `Lineage`      | `string`         | 系統 / 種類                                    |
| `CreatedAt`    | `string`         | 誕生日時（ISO 8601フォーマット）               |
| `AliveSeconds` | `long`           | 生存時間（秒）                                 |
| `Vitality`     | `VitalityStatus` | 生命状態（スタミナ・満腹度・アクティビティ）   |
| `Emotion`      | `EmotionStatus`  | 感情状態（ストレス・信頼度・ヒート）           |
| `Growth`       | `GrowthStatus`   | 成長状態（マイセルリンク・成長段階）           |
| `State`        | `string`         | 動作状態 (`"wakeup"`, `"sleep"`, `"eat"` など) |
| `Mood`         | `string`         | 気分 / 表情 (`"normal"`, `"smile"` など)       |

#### `VitalityStatus`
| プロパティ | 型       | 説明                                   |
| :--------- | :------- | :------------------------------------- |
| `Stamina`  | `double` | スタミナ値 (0.0 ～ 100.0)              |
| `Fullness` | `double` | 満腹度 (0.0 ～ 100.0)                  |
| `Activity` | `double` | アクティビティ / 元気度 (0.0 ～ 100.0) |

#### `EmotionStatus`
| プロパティ | 型       | 説明                         |
| :--------- | :------- | :--------------------------- |
| `Stress`   | `double` | ストレス値 (0.0 ～ 100.0)    |
| `Trust`    | `double` | 信頼度 (0.0 ～ 100.0)        |
| `Heat`     | `double` | ヒート / 熱量 (0.0 ～ 100.0) |

#### `GrowthStatus`
| プロパティ     | 型       | 説明                       |
| :------------- | :------- | :------------------------- |
| `MycelialLink` | `double` | マイセルリンク蓄積値       |
| `GrowthStage`  | `string` | 成長段階ID (例: `"spore"`) |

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

        // ポチョム菌の全体ステータスを取得
        GetStateResult result = await client.GetStateAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            if (result.Response?.Loaded == true && result.Response.Status != null)
            {
                var status = result.Response.Status;
                
                Console.WriteLine($"--- {status.Name} ({status.Lineage}) の状態 ---");
                Console.WriteLine($"成長段階: {status.Growth.GrowthStage}");
                Console.WriteLine($"満腹度: {status.Vitality.Fullness:F1} / 100");
                Console.WriteLine($"スタミナ: {status.Vitality.Stamina:F1} / 100");
                Console.WriteLine($"信頼度: {status.Emotion.Trust:F1} / 100");
                Console.WriteLine($"状態: {status.State} / 機嫌: {status.Mood}");
            }
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"エラー: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- 本APIは `/state` エンドポイントを呼び出し、ロード済みの基本ステータスを一括取得します。
- セーブデータが未読み込みの状態で呼び出すと、サーバーは `Loaded = false` を返し、`GetStateResult.State` は **`ConnectionState.Error`** となります。
- `GetStateResult.State` は「接続状態」、`GetStateResponse.Loaded` は「セーブデータのロード状態」を示します。両者は役割が異なるため、返却モデル上では別階層に配置されています。