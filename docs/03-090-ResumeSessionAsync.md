# `ResumeSessionAsync`

過去に `PrepareSessionAsync` 等で定義・登録済みの拡張パラメータ構造を指定し、外部アプリケーションの連携セッションを再開（アクティブ化）します。

---

## 📌 メソッド仕様

```csharp
public async Task<ResumeSessionResult> ResumeSessionAsync(string appName, IReadOnlyList<string> paths)
```

* **対応HTTPエンドポイント**: `POST /external/resume`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名    | 型                      | 必須  | 説明                                               |
| :-------- | :---------------------- | :---: | :------------------------------------------------- |
| `appName` | `string`                |  －   | アプリケーションの表示名（例: `"マイアプリ"`）     |
| `paths`   | `IReadOnlyList<string>` |   ○   | 利用を再開したい登録済み拡張パラメータのパスリスト |

※ `AppId` については、`PochomkinClient` インスタンス作成時に渡した ID が自動的にリクエストへ設定されます。

---

## 📤 戻り値: `ResumeSessionResult`

| プロパティ | 型                       | 説明                                                          |
| :--------- | :----------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`        | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `ResumeSessionResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                 | 処理結果メッセージ                                            |

### 🔍 `ResumeSessionResponse` の構造

| プロパティ     | 型             | 説明                                                                             |
| :------------- | :------------- | :------------------------------------------------------------------------------- |
| `Ok`           | `bool`         | セッションの再開が正常に行われたか (`true`)                                      |
| `MissingPaths` | `List<string>` | セーブデータ内に存在しなかった（未定義または欠落している）パラメータパスのリスト |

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

        // 利用を再開する拡張パラメータのパス一覧
        var paths = new List<string>
        {
            "abilities.hp",
            "abilities.str"
        };

        // 既存セッションの再開
        ResumeSessionResult result = await client.ResumeSessionAsync("マイアプリ", paths);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("外部連携セッションの再開に成功しました！");

            // 再開後、パラメータの値を取得
            var valuesResult = await client.GetValuesAsync(paths);
            if (valuesResult.Response?.Ok == true)
            {
                foreach (var kvp in valuesResult.Response.Values)
                {
                    Console.WriteLine($"- {kvp.Key}: {kvp.Value.GetStringValue()}");
                }
            }
        }
        else if (result.Response?.MissingPaths.Count > 0)
        {
            Console.WriteLine("以下のパラメータがセーブデータ内に見つかりません（未定義）:");
            foreach (var missing in result.Response.MissingPaths)
            {
                Console.WriteLine($"  - {missing}");
            }
            Console.WriteLine("PrepareSessionAsync を呼び出してパラメータを定義・初期化してください。");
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
- 過去に `PrepareSessionAsync` で同一のセーブデータ内に拡張パラメータを登録済みである場合、アプリの次回起動時や続きからプレイする際には本APIを呼び出してセッションを復元します。
- 指定した `paths` の中に 1 つでもセーブデータ未存在のキーが含まれている場合、サーバーは `ok = false` と欠落パスの一覧（`missing_paths`）を返します。
- 欠落が検出された場合は、`PrepareSessionAsync` を呼び出して新規または補完のパラメータ定義を行うフローに分岐させる設計が推奨されます。
- セッションが再開されると、サーバー側のプレイ履歴（`played` 情報）の最終アクセス日時（`last_date`）が自動更新されます。
- 本APIは既存の拡張パラメータを再アクティブ化するだけで、定義内容（型・Min/Max・初期値など）を上書きすることはありません