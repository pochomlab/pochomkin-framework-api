# `AddStandardValuesAsync`

ポチョム菌の標準パラメータ（満腹度・スタミナ・信頼度・ストレスなど）の値に対して加算・減算（増減操作）を行います。

---

## 📌 メソッド仕様

```csharp
public async Task<AddStandardValuesResult> AddStandardValuesAsync(Dictionary<string, double> values)
```

* **対応HTTPエンドポイント**: `POST /external/status/standard/add`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名   | 型                           | 必須  | 説明                                                                                                                             |
| :------- | :--------------------------- | :---: | :------------------------------------------------------------------------------------------------------------------------------- |
| `values` | `Dictionary<string, double>` |   ○   | 加減算したい標準パラメータのパスと変化量（delta）のマップ（例: `"vitality.fullness" => 10.0`, `"emotion.stress" => -15.0` など） |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が自動的にリクエストへ設定されます。

---

## 📤 戻り値: `AddStandardValuesResult`

| プロパティ | 型                           | 説明                                                          |
| :--------- | :--------------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`            | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `AddStandardValuesResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                     | 処理結果メッセージ                                            |

### 🔍 `AddStandardValuesResponse` の構造

| プロパティ     | 型             | 説明                                                                     |
| :------------- | :------------- | :----------------------------------------------------------------------- |
| `Ok`           | `bool`         | 加算・減算処理が正常に実行されたか (`true`)                              |
| `MissingPaths` | `List<string>` | セーブデータ内に存在しなかった（適用できなかった）パラメータパスのリスト |

---

## 💻 コード例

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PochomLab.PochomkinApi;
using PochomLab.PochomkinApi.Constants;
using PochomLab.PochomkinApi.Definitions;
using PochomLab.PochomkinApi.Messages;

class Program
{
    static async Task Main(string[] args)
    {
        string appId = "my-app";
        using var client = new PochomkinClient("http://localhost:8000", appId);

        // 標準パラメータの変化量（増減値）を指定
        var deltas = new Dictionary<string, double>
        {
            { "vitality.fullness", 10.0 },   // 満腹度 +10
            { "vitality.stamina", 5.0 },     // スタミナ +5
            { "emotion.stress", -15.0 }     // ストレス -15
        };

        // 標準パラメータの加減算を実行
        AddStandardValuesResult result = await client.AddStandardValuesAsync(deltas);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("標準パラメータの加減算に成功しました！");
        }
        else if (result.Response?.MissingPaths.Count > 0)
        {
            Console.WriteLine("以下のパスは見つかりませんでした:");
            foreach (var path in result.Response.MissingPaths)
            {
                Console.WriteLine($"  - {path}");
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
- 対象となる標準カテゴリは `vitality`（スタミナ、満腹度、アクティビティ）、`emotion`（ストレス、信頼度、ヒート）、および `growth.mycelial_link` です。定数クラス `StandardStatusPaths`（例: `StandardStatusPaths.Fullness`）を利用してパスを指定するのが安全です。
- 加算後の数値はバックエンド側で定義範囲（`min` / `max`、通常は 0.0 ～ 100.0）内に自動的にクランプ（`clamp`）されるため、上限超過や下限割り込みの心配はありません。
- 本APIは標準パラメータ専用であり、拡張パラメータ（abilities.hp など）は対象外です。 