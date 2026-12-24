# `GetVersionAsync`

AIポチョム菌サーバーのバージョン情報（バージョン番号、ビルド番号、アプリケーション名）を取得します。

---

## 📌 メソッド仕様

```csharp
public async Task<GetVersionResult> GetVersionAsync()
```

* **対応HTTPエンドポイント**: `GET /version`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし

---

## 📤 戻り値: `GetVersionResult`

| プロパティ | 型                    | 説明                                                          |
| :--------- | :-------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`     | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `GetVersionResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`              | 処理結果メッセージ                                            |

### 🔍 `GetVersionResponse` の構造

| プロパティ | 型            | 説明                                  |
| :--------- | :------------ | :------------------------------------ |
| `Ok`       | `bool`        | 通信・処理が成功したかどうか (`true`) |
| `Data`     | `VersionInfo` | バージョン詳細情報                    |

### 🔍 `VersionInfo` の構造

| プロパティ | 型       | 説明                                           |
| :--------- | :------- | :--------------------------------------------- |
| `Version`  | `string` | セマンティックバージョン（例: `"0.1.0"`）      |
| `Build`    | `string` | ビルド番号 / ビルド日付（例: `"20260910"`）    |
| `Name`     | `string` | アプリケーション識別名（例: `"ai-pochomkin"`） |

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

        // サーバーのバージョン情報を取得
        GetVersionResult result = await client.GetVersionAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            var info = result.Response.Data;
            Console.WriteLine($"アプリ名: {info.Name}");
            Console.WriteLine($"バージョン: {info.Version}");
            Console.WriteLine($"ビルド: {info.Build}");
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
- サーバー側の `data/application.yaml` ファイルから情報を取得して返却します。