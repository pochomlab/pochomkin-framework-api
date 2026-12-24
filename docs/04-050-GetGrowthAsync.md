# `GetGrowthAsync`

ポチョム菌の現在の成長状態（マイセルリンク蓄積値・成長段階ID）および定義されている全成長段階のリスト（名前、表示ラベル、基準値）を取得します。

---

## 📌 メソッド仕様

```csharp
public async Task<GetGrowthResult> GetGrowthAsync()
```

* **対応HTTPエンドポイント**: `POST /external/status/growth`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし（`PochomkinClient` 生成時に渡した `AppId` が自動的にリクエストへ設定されます）

---

## 📤 戻り値: `GetGrowthResult`

| プロパティ | 型                   | 説明                                                          |
| :--------- | :------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`    | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `GetGrowthResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`             | 処理結果メッセージ                                            |

### 🔍 `GetGrowthResponse` の構造

| プロパティ | 型                  | 説明                                  |
| :--------- | :------------------ | :------------------------------------ |
| `Ok`       | `bool`              | 通信・処理が成功したかどうか (`true`) |
| `Growth`   | `GrowthStatus?`     | 現在の成長状態データ                  |
| `Stages`   | `List<GrowthStage>` | 定義されている全成長段階の定義リスト  |

### 🔍 サブモデルの構造

#### `GrowthStatus`
| プロパティ     | 型       | 説明                                                       |
| :------------- | :------- | :--------------------------------------------------------- |
| `MycelialLink` | `double` | マイセルリンクの現在蓄積値                                 |
| `GrowthStage`  | `string` | 現在の成長段階ID（例: `"spore"`, `"child"`, `"adult"` 等） |

#### `GrowthStage`
| プロパティ | 型       | 説明                                                     |
| :--------- | :------- | :------------------------------------------------------- |
| `Name`     | `string` | 成長段階識別名（例: `"spore"`）                          |
| `Label`    | `string` | UI表示用ラベル名（例: `"胞子"`）                         |
| `Value`    | `double` | 該当の成長段階に到達するために必要なマイセルリンク基準値 |

---

## 💻 コード例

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

        // 成長状態の取得
        GetGrowthResult result = await client.GetGrowthAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            var growth = result.Response.Growth;
            var stages = result.Response.Stages;

            if (growth != null)
            {
                Console.WriteLine($"--- ポチョム菌の成長情報 ---");
                Console.WriteLine($"現在の段階: {growth.GrowthStage}");
                Console.WriteLine($"マイセルリンク蓄積値: {growth.MycelialLink:F2}");
            }

            Console.WriteLine("\n--- 全成長段階一覧 ---");
            foreach (var stage in stages)
            {
                Console.WriteLine($"- [{stage.Name}] {stage.Label} (必要値: {stage.Value})");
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
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります（未準備の場合は `ok = false` となり `MSG.ExternalSessionNotPrepared` メッセージが返されます）。
- ポチョム菌の成長（マイセルリンクの蓄積）は信頼度やお世話の頻度によってバックエンド（LifeCore）で管理されています。