# `MoodAsync`

ポチョム菌の気分（表情・ポーズ）を外部アプリケーションから一時的・明示的に変更・指定します。

---

## 📌 メソッド仕様

```csharp
public Task<ExternalActionResult> MoodAsync(string mood)
```

* **対応HTTPエンドポイント**: `POST /external/action/mood`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名 | 型       | 必須  | 説明                                                                                                      |
| :----- | :------- | :---: | :-------------------------------------------------------------------------------------------------------- |
| `mood` | `string` |   ○   | 設定したい気分の識別名（例: `"smile"`, `"angry"`, `"thinking"` など。`MoodNames` 定数クラスの利用を推奨） |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が自動的にリクエストへ設定されます。

---

## 📤 戻り値: `ExternalActionResult`

| プロパティ | 型                        | 説明                                                           |
| :--------- | :------------------------ | :------------------------------------------------------------- |
| `State`    | `ConnectionState`         | 接続状態 (`Ready`, `NotRunning`, `Error`)                      |
| `Response` | `ExternalActionResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ）  |
| `Message`  | `string`                  | 処理結果メッセージ（成功時は `"Mood processing successful."`） |

### 🔍 `ExternalActionResponse` の構造

| プロパティ | 型     | 説明                                            |
| :--------- | :----- | :---------------------------------------------- |
| `Ok`       | `bool` | 気分変更処理が正常に受領・適用されたか (`true`) |

---

## 🎭 指定可能な気分（`Mood`）の値

`PochomLab.PochomkinApi.Constants.MoodNames` 定数クラスに定義されている文字列を指定できます。

| 定数名 (`MoodNames.xxx`) | 文字列値      | 説明 / 対応ポーズ  |
| :----------------------- | :------------ | :----------------- |
| `MoodNames.Normal`       | `"normal"`    | 通常（デフォルト） |
| `MoodNames.Smile`        | `"smile"`     | 笑顔 / 喜び        |
| `MoodNames.Confused`     | `"confused"`  | 困り顔 / 混乱      |
| `MoodNames.Angry`        | `"angry"`     | 怒り               |
| `MoodNames.Sad`          | `"sad"`       | 悲しみ             |
| `MoodNames.Surprised`    | `"surprised"` | 驚き               |
| `MoodNames.Thinking`     | `"thinking"`  | 考え中             |
| `MoodNames.Dizzy`        | `"dizzy"`     | 目をまわす         |
| `MoodNames.Hungry`       | `"hungry"`    | 空腹               |
| `MoodNames.Sleepy`       | `"sleepy"`    | 眠気               |

---

## 💻 コード例

```csharp
using System;
using System.Threading.Tasks;
using PochomLab.PochomkinApi;
using PochomLab.PochomkinApi.Constants;
using PochomLab.PochomkinApi.Definitions;

class Program
{
    static async Task Main(string[] args)
    {
        string appId = "my-app";
        using var client = new PochomkinClient("http://localhost:8000", appId);

        // ポチョム菌の気分を「笑顔（smile）」に変更
        ExternalActionResult result = await client.MoodAsync(MoodNames.Smile);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("ポチョム菌が笑顔になりました！");
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"気分変更に失敗しました: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります（未準備の場合は `ok = false` が返されます）。
- 気分（`mood`）が変更されると、サーバー（LifeCore）のステータス情報が更新され、Web UI や外部アプリで取得するポーズ画像（`GetPoseImageBytesAsync` など）の参照先ポーズが連動して切り替わります。
- 定義に存在しない不正な文字列を渡した場合は、サーバー側で検証（`is_valid_mood`）が行われ、`ok = false` が返されます。
- 気分（mood）の変更は表示上のポーズ切り替えのみを行うものであり、標準パラメータ（ストレス・信頼度など）の数値には影響しません。