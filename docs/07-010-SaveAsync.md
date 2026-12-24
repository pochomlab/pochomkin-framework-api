# `SaveAsync`

現在ロードされているポチョム菌のセーブデータ（生命パラメータ・外部拡張パラメータ等）を、即座にディスク（`data/play/`）へ手動保存（セーブ）します。

---

## 📌 メソッド仕様

```csharp
public Task<ExternalActionResult> SaveAsync()
```

* **対応HTTPエンドポイント**: `POST /external/action/save`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし（`PochomkinClient` インスタンス生成時に渡した `AppId` が自動的にリクエストへ設定されます）

---

## 📤 戻り値: `ExternalActionResult`

| プロパティ | 型                        | 説明                                                           |
| :--------- | :------------------------ | :------------------------------------------------------------- |
| `State`    | `ConnectionState`         | 接続状態 (`Ready`, `NotRunning`, `Error`)                      |
| `Response` | `ExternalActionResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ）  |
| `Message`  | `string`                  | 処理結果メッセージ（成功時は `"Save processing Successful."`） |

### 🔍 `ExternalActionResponse` の構造

| プロパティ | 型     | 説明                                  |
| :--------- | :----- | :------------------------------------ |
| `Ok`       | `bool` | セーブ処理が正常に完了したか (`true`) |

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

        // 明示的なセーブ処理の実行
        ExternalActionResult result = await client.SaveAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("ポチョム菌のセーブデータを即時保存しました！");
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"セーブ失敗: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります（未準備の場合は `ok = false` が返されます）。
- **自動セーブとの関係**:
  - ポチョム菌サーバー（LifeCore）は通常、10分（600秒）間隔のバックグラウンドタイマー処理でメモリ上のステータスをディスクに永続化しています。
  - 本APIを呼び出すことで、タイマーを待たずに外部アプリのキリが良いタイミング（ミニゲーム終了時、ステージクリア時、アプリ終了時など）で即時に最新状態をディスク（`save.yaml` および `play_data.yaml`）へ保存できます。
 - 本APIは外部連携セッションが有効な場合のみ保存処理が実行されます。セッションが存在しない場合は `ok = false` が返され、保存は行われません。