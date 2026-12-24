# `GetStandardDefinitionsAsync`

ポチョム菌の標準パラメータ（バイタリティ・感情系など）の定義情報（表示ラベル・説明テキスト・データ型・最小値/最大値）を取得します。

---

## 📌 メソッド仕様

```csharp
public async Task<GetDefinitionsResult> GetStandardDefinitionsAsync(IReadOnlyList<string> paths)
```

* **対応HTTPエンドポイント**: `POST /external/status/standard/definitions`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名  | 型                      | 必須  | 説明                                                                                                                                                                                    |
| :------ | :---------------------- | :---: | :-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `paths` | `IReadOnlyList<string>` |   ○   | 定義を取得したい標準パラメータのパスリスト（例: `"vitality.stamina"`, `"emotion.trust"` など）。`StandardStatusPaths.AllDefinitionPaths` を指定することで全標準定義を一括取得できます。 |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が自動的にリクエストへ設定されます。

---

## 📤 戻り値: `GetDefinitionsResult`

| プロパティ | 型                        | 説明                                                          |
| :--------- | :------------------------ | :------------------------------------------------------------ |
| `State`    | `ConnectionState`         | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `GetDefinitionsResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                  | 処理結果メッセージ                                            |

### 🔍 `GetDefinitionsResponse` の構造

| プロパティ    | 型                                   | 説明                                                                                     |
| :------------ | :----------------------------------- | :--------------------------------------------------------------------------------------- |
| `Ok`          | `bool`                               | 通信・処理が成功したかどうか (`true`)                                                    |
| `Definitions` | `Dictionary<string, DefinitionItem>` | キーをパラメータパス（例: `"vitality.stamina"`）、値を `DefinitionItem` とする定義マップ |

### 🔍 `DefinitionItem` の構造

| プロパティ    | 型        | 説明                                                           |
| :------------ | :-------- | :------------------------------------------------------------- |
| `Ok`          | `bool`    | 対象パスの定義が存在したかどうか                               |
| `Label`       | `string`  | 表示用ラベル名（例: `"スタミナ"`, `"信頼度"`）                 |
| `Description` | `string`  | パラメータの説明文                                             |
| `Type`        | `string`  | データ型 (`"int"`, `"float"`, `"string"`, `"bool"`)            |
| `Min`         | `double?` | 最小値（数値型の場合）                                         |
| `Max`         | `double?` | 最大値（数値型の場合）                                         |
| `IsNumeric`   | `bool`    | 数値型（`int` または `float`）かどうかを示すヘルパープロパティ |
| `HasRange`    | `bool`    | 最小値・最大値がともに設定されているかを示すヘルパープロパティ |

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
        using var client = new PochomkinClient("http://localhost:8000", "my-app");

        // 定義を一括取得したい標準パラメータのパス
        var paths = new List<string>
        {
            "vitality.stamina",
            "emotion.trust"
        };

        // 標準パラメータ定義の取得
        GetDefinitionsResult result = await client.GetStandardDefinitionsAsync(paths);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            foreach (var kvp in result.Response.Definitions)
            {
                string path = kvp.Key;
                var def = kvp.Value;

                if (def.Ok)
                {
                    Console.WriteLine($"[{path}]");
                    Console.WriteLine($"  ラベル: {def.Label}");
                    Console.WriteLine($"  説明: {def.Description}");
                    Console.WriteLine($"  型: {def.Type} (範囲: {def.Min} ～ {def.Max})");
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
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` などで外部連携セッションを開始しておく必要があります。（未準備の場合は `ok = false` となり `MSG.ExternalSessionNotPrepared` メッセージが返されます）
- クラスライブラリの定数 `StandardStatusPaths.AllDefinitionPaths` を指定することで、主要な標準パラメータ定義を一括指定できます。
- 本APIは標準パラメータの定義のみを取得します。外部アプリが定義した拡張パラメータの定義を取得する場合は、`GetExtendedDefinitionsAsync` を使用してください。