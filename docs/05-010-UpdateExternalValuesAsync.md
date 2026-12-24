# `UpdateExternalValuesAsync`

指定したパラメータパス（主に拡張パラメータ）の値を、指定した新しい値で上書き更新します。

---

## 📌 メソッド仕様

```csharp
public async Task<ExternalUpdateValuesResult> UpdateExternalValuesAsync(Dictionary<string, object?> values)
```

* **対応HTTPエンドポイント**: `POST /external/status/update`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名   | 型                            | 必須  | 説明                                                                                                                           |
| :------- | :---------------------------- | :---: | :----------------------------------------------------------------------------------------------------------------------------- |
| `values` | `Dictionary<string, object?>` |   ○   | 更新したいパラメータパスと設定値のキーバリューマップ（例: `"abilities.hp" => 120`, `"personality.archetype" => "brave"` など） |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が自動的にリクエストへ設定されます。

---

## 📤 戻り値: `ExternalUpdateValuesResult`

| プロパティ | 型                        | 説明                                                          |
| :--------- | :------------------------ | :------------------------------------------------------------ |
| `State`    | `ConnectionState`         | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `ExternalUpdateResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                  | 処理結果メッセージ                                            |

### 🔍 `ExternalUpdateResponse` の構造

| プロパティ     | 型             | 説明                                                                     |
| :------------- | :------------- | :----------------------------------------------------------------------- |
| `Ok`           | `bool`         | 通信および更新処理が正常に行われたか (`true`)                            |
| `MissingPaths` | `List<string>` | セーブデータ内に存在しなかった（更新できなかった）パラメータパスのリスト |

---

## 💻 コード例

```csharp
using System;
using System.Collections.Generic;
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

        // 更新したい拡張パラメータのパスと値を辞書形式で設定
        var updateValues = new Dictionary<string, object?>
        {
            { "abilities.hp", 120 },
            { "personality.archetype", "brave" }
        };

        // パラメータ値の一括更新
        ExternalUpdateValuesResult result = await client.UpdateExternalValuesAsync(updateValues);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("拡張パラメータの更新に成功しました！");
        }
        else if (result.Response?.MissingPaths.Count > 0)
        {
            Console.WriteLine("以下のパラメータは未定義のため更新できませんでした:");
            foreach (var missingPath in result.Response.MissingPaths)
            {
                Console.WriteLine($"  - {missingPath}");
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
- 指定した `paths` の中に未定義のパラメータが含まれている場合、そのキーは更新されず `MissingPaths` に追加されて返却されます。あらかじめ `PrepareSessionAsync` で定義を登録しておく必要があります。
- サーバー側（`app/external/utils.py` の `clamp_value`）でパラメータ定義に合わせた型変換および数値の範囲制限（`min` / `max` の制限）が自動適用されます。
- 本APIは拡張パラメータ専用です。`vitality.stamina` や `emotion.trust` などの標準パラメータは更新対象ではなく、指定しても `MissingPaths` に含まれ更新されません。