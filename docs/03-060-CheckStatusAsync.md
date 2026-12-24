# `CheckStatusAsync`

外部連携向けにサーバーの起動状態およびセーブデータ（プレイデータ）のロード状況を確認します。

---

## 📌 メソッド仕様

```csharp
public async Task<CheckStatusResult> CheckStatusAsync()
```

* **対応HTTPエンドポイント**: `GET /external/ready`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし

---

## 📤 戻り値: `CheckStatusResult`

| プロパティ | 型                     | 説明                                      |
| :--------- | :--------------------- | :---------------------------------------- |
| `State`    | `ConnectionState`      | 接続状態 (`Ready`, `NotRunning`, `Error`) |
| `Response` | `CheckStatusResponse?` | サーバーからの応答（接続成功時のみ）      |
| `Message`  | `string`               | 処理結果メッセージ                        |

### 🔍 `CheckStatusResponse` の構造

| プロパティ | 型       | 説明                                                           |
| :--------- | :------- | :------------------------------------------------------------- |
| `Ok`       | `bool`   | 通信・処理が成功したかどうか (`true`)                          |
| `Loaded`   | `bool`   | セーブデータがアクティブにロードされているかどうか             |
| `BookPath` | `string` | 現在ロードされているセーブデータ（プレイ領域）のフォルダ識別名 |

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

        // 外部連携の準備状態を確認
        CheckStatusResult result = await client.CheckStatusAsync();

        if (result.State == ConnectionState.Ready)
        {
            if (result.Response?.Loaded == true)
            {
                Console.WriteLine("外部連携の準備が完了しています。");
                Console.WriteLine($"ロード中データ: {result.Response?.BookPath}");
            }
            else 
            {
                Console.WriteLine("サーバーは起動していますが、セーブデータがロードされていません。");
                Console.WriteLine("LoadPlaySaveAsync などを実行してセーブデータを読み込んでください。");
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
- **`CheckReadyAsync()` との違い**:
  - `CheckReadyAsync()` (`GET /ready`): サーバープロセスの起動有無と起動モード（`web` / `core`）を確認する基本チェック。
  - `CheckStatusAsync()` (`GET /external/ready`): 外部アプリがポチョム菌のステータス参照・更新・連携アクションを行える状態か（**セーブデータがロードされているか**）まで踏まえて確認するチェック。
- セーブデータが読み込まれていない状態（タイトルのセーブデータ選択画面など）で呼び出すと、`result.Response.Loaded` は **`false`** となります。この状態のまま外部パラメータ操作等を行うとエラーになるため、事前にこのメソッドで接続状態を検証するのが安全です。
- セーブデータがロードされていない場合、`BookPath` は空文字（""）として返されます。