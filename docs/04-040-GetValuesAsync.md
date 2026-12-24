# `GetValuesAsync`

指定したパラメータパス（標準パラメータ・拡張パラメータ問わず）の現在の値を一括取得します。

---

## 📌 メソッド仕様

```csharp
public async Task<GetValuesResult> GetValuesAsync(IReadOnlyList<string> paths)
```

* **対応HTTPエンドポイント**: `POST /external/status/values`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名  | 型                      | 必須  | 説明                                                                                    |
| :------ | :---------------------- | :---: | :-------------------------------------------------------------------------------------- |
| `paths` | `IReadOnlyList<string>` |   ○   | 値を取得したいパラメータパスのリスト（例: `"vitality.stamina"`, `"abilities.hp"` など） |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が自動的にリクエストへ設定されます。

---

## 📤 戻り値: `GetValuesResult`

| プロパティ | 型                   | 説明                                                          |
| :--------- | :------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`    | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `GetValuesResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`             | 処理結果メッセージ                                            |

### 🔍 `GetValuesResponse` の構造

| プロパティ | 型                              | 説明                                                                    |
| :--------- | :------------------------------ | :---------------------------------------------------------------------- |
| `Ok`       | `bool`                          | 通信・処理が成功したかどうか (`true`)                                   |
| `Values`   | `Dictionary<string, ValueItem>` | キーをパラメータパス、値を `ValueItem` とする型変換ヘルパー付き値マップ |

### 🔍 `ValueItem` の構造

| プロパティ / メソッド | 型        | 説明                                        |
| :-------------------- | :-------- | :------------------------------------------ |
| `Ok`                  | `bool`    | 対象パスの値が存在したかどうか              |
| `Value`               | `JToken?` | JSONトークン形式の生の型オブジェクト        |
| `GetStringValue()`    | `string`  | 文字列形式で値を取得（Null/型変換対策済み） |
| `GetIntValue()`       | `int?`    | 整数（`int`）形式で値を取得                 |
| `GetDoubleValue()`    | `double?` | 実数（`double`）形式で値を取得              |
| `GetFloatValue()`     | `float?`  | 単精度実数（`float`）形式で値を取得         |
| `GetLongValue()`      | `long?`   | 長整数（`long`）形式で値を取得              |
| `GetBoolValue()`      | `bool?`   | 真偽値（`bool`）形式で値を取得              |

---

## 💻 コード例

```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PochomLab.PochomkinApi;
using PochomLab.PochomkinApi.Constants;
using PochomLab.PochomkinApi.Definitions;

class Program
{
    static async Task Main(string[] args)
    {
        string appId = "my-app";
        using var client = new PochomkinClient("http://localhost:8000", appId);

        // 標準パラメータおよび拡張パラメータのパスを指定
        var paths = new List<string>
        {
            "vitality.stamina",
            "vitality.fullness",
            "emotion.trust",
            "abilities.hp",
            "abilities.str"
        };

        // パラメータ値の一括取得
        GetValuesResult result = await client.GetValuesAsync(paths);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            foreach (var kvp in result.Response.Values)
            {
                string path = kvp.Key;
                var item = kvp.Value;

                if (item.Ok)
                {
                    Console.WriteLine($"[{path}] = {item.GetStringValue()}");
                }
                else
                {
                    Console.WriteLine($"[{path}] は取得できませんでした。");
                }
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
- `"vitality.stamina"` などの **標準パラメータ** と、`"abilities.hp"` などの **拡張パラメータ** の両方を同一リクエストで混在指定し、一括取得することが可能です。
- 戻り値の `ValueItem` には型安全に値を取り出せる `GetIntValue()` や `GetDoubleValue()` などのヘルパーメソッドが備わっているため、キャスト処理の手間を軽減できます。
- 本APIはパラメータの「現在値」を取得するものであり、ラベルや説明文などの定義情報は返しません。定義を取得する場合は `GetStandardDefinitionsAsync` または `GetExtendedDefinitionsAsync` を使用してください。  