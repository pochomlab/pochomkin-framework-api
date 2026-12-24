# `GetExtendedDefinitionsAsync`

外部アプリケーションが `PrepareSessionAsync` などで定義・登録した拡張パラメータの定義情報（表示ラベル・説明テキスト・データ型・最小値/最大値）を取得します。

---

## 📌 メソッド仕様

```csharp
public async Task<GetDefinitionsResult> GetExtendedDefinitionsAsync(IReadOnlyList<string> paths)
```

* **対応HTTPエンドポイント**: `POST /external/status/extended/definitions`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名  | 型                      | 必須  | 説明                                                                                          |
| :------ | :---------------------- | :---: | :-------------------------------------------------------------------------------------------- |
| `paths` | `IReadOnlyList<string>` |   ○   | 定義を取得したい拡張パラメータのパスリスト（例: `"abilities.hp"`, `"traits.curiosity"` など） |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が自動的にリクエストへ設定されます。

---

## 📤 戻り値: `GetDefinitionsResult`

| プロパティ | 型                        | 説明                                                          |
| :--------- | :------------------------ | :------------------------------------------------------------ |
| `State`    | `ConnectionState`         | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `GetDefinitionsResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                  | 処理結果メッセージ                                            |

### 🔍 `GetDefinitionsResponse` の構造

| プロパティ    | 型                                   | 説明                                                                                 |
| :------------ | :----------------------------------- | :----------------------------------------------------------------------------------- |
| `Ok`          | `bool`                               | 通信・処理が成功したかどうか (`true`)                                                |
| `Definitions` | `Dictionary<string, DefinitionItem>` | キーをパラメータパス（例: `"abilities.hp"`）、値を `DefinitionItem` とする定義マップ |

### 🔍 `DefinitionItem` の構造

| プロパティ    | 型        | 説明                                                           |
| :------------ | :-------- | :------------------------------------------------------------- |
| `Ok`          | `bool`    | 対象パスの定義が存在したかどうか                               |
| `Label`       | `string`  | 表示用ラベル名（例: `"体力"`）                                 |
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
using PochomLab.PochomkinApi.Definitions;

class Program
{
    static async Task Main(string[] args)
    {
        string appId = "my-app";
        using var client = new PochomkinClient("http://localhost:8000", appId);

        // 定義を取得したい拡張パラメータのパス一覧
        var paths = new List<string>
        {
            "abilities.hp",
            "abilities.str"
        };

        // 拡張パラメータ定義の取得
        GetDefinitionsResult result = await client.GetExtendedDefinitionsAsync(paths);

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
                else
                {
                    Console.WriteLine($"[{path}] の定義がセーブデータ内に見つかりません。");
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
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` でセッションを準備・有効化しておく必要があります（未有効化の場合は `ok = false` となり `MSG.ExternalSessionNotPrepared` メッセージが返されます）。
- `GetStandardDefinitionsAsync()` が標準パラメータ用であるのに対し、本メソッドはセーブデータの `param_exts_defs` に動的追加されたアプリ独自のパラメータ定義を取得するために使用します。