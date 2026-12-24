# `QuitCoreAsync`

コアサーバー（`ai-pochomkin-core.exe` 等）に対して、安全な終了（シャットダウン）リクエストを送信します。

---

## 📌 メソッド仕様

```csharp
public async Task<QuitCoreResult> QuitCoreAsync()
```

* **対応HTTPエンドポイント**: `POST /core/quit`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし

---

## 📤 戻り値: `QuitCoreResult`

| プロパティ | 型                  | 説明                                                          |
| :--------- | :------------------ | :------------------------------------------------------------ |
| `State`    | `ConnectionState`   | 接続および処理状態 (`Ready`, `NotRunning`, `Error`)           |
| `Response` | `QuitCoreResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`            | 処理結果メッセージ                                            |

### 🔍 `QuitCoreResponse` の構造

| プロパティ | 型     | 説明                                        |
| :--------- | :----- | :------------------------------------------ |
| `Ok`       | `bool` | 終了リクエストが正常に受付されたか (`true`) |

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

        // コアサーバーに終了要求を送信
        QuitCoreResult result = await client.QuitCoreAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("コアサーバーの終了リクエストを受け付けました。");
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーは起動していません。");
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
- 本APIは、`web` モードではなく **`core` モード** で動作中のサーバープロセスに対して発行します。
- サーバー側はリクエストを受け取った後、バックグラウンドタスクとして非同期でプロセスのシャットダウンを実行します（HTTPステータス `202 Accepted` を返却）。
- Windows環境で PochomkinCoreProcess を使用している場合、内部のプロセス管理（起動・監視・終了）と連携して安全に停止できます。
- Raspberry Pi 環境では、FastAPI のコアモード終了のみが保証されます。OSレベルのプロセス終了（systemdサービス停止など）は別途必要です。
- クライアント側で明示的にコアモードを終了させたい場合に使用できます。