# `CheckReadyAsync`

サーバーの動作状態および起動モード（`web` / `core`）を確認します。

---

## 📌 メソッド仕様

```csharp
public async Task<CheckReadyResult> CheckReadyAsync()
```

* **対応HTTPエンドポイント**: `GET /ready`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし

---

## 📤 戻り値: `CheckReadyResult`

| プロパティ | 型                    | 説明                                           |
| :--------- | :-------------------- | :--------------------------------------------- |
| `State`    | `ConnectionState`     | 接続状態 (`Ready`, `NotRunning`, `Error` など) |
| `Response` | `CheckReadyResponse?` | サーバーからのレスポンス詳細（成功時のみ）     |
| `Message`  | `string`              | 処理結果メッセージまたはエラー理由             |

### 🔍 `CheckReadyResponse` の構造

| プロパティ | 型       | 説明                                     |
| :--------- | :------- | :--------------------------------------- |
| `Ok`       | `bool`   | 通信成功フラグ (`true`)                  |
| `Mode`     | `string` | サーバーモード (`"web"` または `"core"`) |

---

## 💻 コード例

```csharp
using PochomLab.PochomkinApi;
using PochomLab.PochomkinApi.Definitions;

var client = new PochomkinClient("http://localhost:8000", "my-app");

CheckReadyResult result = await client.CheckReadyAsync();

if (result.State == ConnectionState.Ready)
{
    Console.WriteLine($"サーバーモード: {result.Response?.Mode}");
}
else
{
    Console.WriteLine($"接続失敗: {result.Message}");
}
```

---

## ⚠️ 注意事項・備考
- 本メソッドはセーブデータがロードされていない状態でも `ConnectionState.Ready` を返します。
- PochomkinCoreProcess によりコアサーバー（ai-pochomkin-core.exe など）が起動された場合、本メソッドは FastAPI サーバーが完全に起動するまで待機できます。そのため、外部アプリ側では「起動完了チェック」として利用できます。