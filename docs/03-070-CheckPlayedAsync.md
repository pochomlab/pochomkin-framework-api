# `CheckPlayedAsync`

現在のアプリケーション（`AppId`）が、ロード中のセーブデータにおいて過去に連携・プレイされた履歴があるかを確認します。

---

## 📌 メソッド仕様

```csharp
public async Task<CheckPlayedResult> CheckPlayedAsync()
```

* **対応HTTPエンドポイント**: `GET /external/played/{app_id}`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし（`PochomkinClient` のインスタンス生成時に指定した `appId` が自動で使用されます）

---

## 📤 戻り値: `CheckPlayedResult`

| プロパティ | 型                     | 説明                                                          |
| :--------- | :--------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`      | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `CheckPlayedResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`               | 処理結果メッセージ                                            |

### 🔍 `CheckPlayedResponse` の構造

| プロパティ | 型            | 説明                                            |
| :--------- | :------------ | :---------------------------------------------- |
| `Ok`       | `bool`        | 通信・処理が成功したかどうか (`true`)           |
| `Played`   | `PlayedInfo?` | アプリのプレイ履歴情報（未登録の場合は `null`） |

### 🔍 `PlayedInfo` の構造

| プロパティ  | 型       | 説明                                                                    |
| :---------- | :------- | :---------------------------------------------------------------------- |
| `Label`     | `string` | アプリケーションの表示名（例: `"ポチョムミニゲーム"`）                  |
| `FirstDate` | `string` | 初回連携日時（ISO 8601フォーマット、例: `"2026-10-17T12:00:00+09:00"`） |
| `LastDate`  | `string` | 最終連携日時（ISO 8601フォーマット、例: `"2026-10-17T15:30:00+09:00"`） |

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

        // プレイ履歴の有無を確認
        CheckPlayedResult result = await client.CheckPlayedAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            var played = result.Response.Played;

            if (played != null)
            {
                Console.WriteLine($"このセーブデータでは過去に連携済みです。");
                Console.WriteLine($"- 表示名: {played.Label}");
                Console.WriteLine($"- 初回連携日: {played.FirstDate}");
                Console.WriteLine($"- 最終連携日: {played.LastDate}");
            }
            else
            {
                Console.WriteLine("このセーブデータでの連携履歴はありません（初プレイ）。");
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
- 本APIを実行するには、サーバー側でセーブデータ（プレイ領域）がロードされている必要があります（セーブデータ未ロード時はエラーとなります）。
- プレイ履歴情報（`PlayedInfo`）は、**`PrepareSessionAsync()`** や **`ResumeSessionAsync()`** を呼び出して外部連携セッションを開始・再開したタイミングでサーバー側に自動保存・更新されます。
- アプリの起動時に「初回プレイ特典の付与」や「復帰プレイヤー向けメッセージの表示」などを判定する際に活用できます。