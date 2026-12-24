# `CreateEventPageWithBackgroundImagePathAsync`

ローカルの背景画像ファイルのパスを指定して、ポチョム菌の物語（EPUB）に挿入する新しいイベントページを生成・追加します。

---

## 📌 メソッド仕様

```csharp
public async Task<ExternalEventPageResult> CreateEventPageWithBackgroundImagePathAsync(
    string eventId,
    string message,
    string backgroundImagePath,
    string templateId = "default"
)
```

* **対応HTTPエンドポイント**: `POST /external/event/page`（内部で画像を Base64 エンコードして送信）
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名                | 型       | 必須  | デフォルト値 | 説明                                                             |
| :-------------------- | :------- | :---: | :----------: | :--------------------------------------------------------------- |
| `eventId`             | `string` |   ○   |      －      | イベント識別子（生成されるページ画像ID等の作成に使用）           |
| `backgroundImagePath` | `string` |   ○   |      －      | 背景画像ファイルのローカルパス（例: `"C:/Images/event_bg.png"`） |
| `templateId`          | `string` |  －   | `"default"`  | 使用するレイアウトテンプレートのID                               |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が内部で自動適用されます。

---

## 📤 戻り値: `ExternalEventPageResult`

| プロパティ | 型                           | 説明                                                               |
| :--------- | :--------------------------- | :----------------------------------------------------------------- |
| `State`    | `ConnectionState`            | 接続状態 (`Ready`, `NotRunning`, `Error`)                          |
| `Response` | `ExternalEventPageResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ）      |
| `Message`  | `string`                     | 処理結果メッセージ（成功時は `"Event page creation Successful."`） |

### 🔍 `ExternalEventPageResponse` の構造

| プロパティ | 型     | 説明                                            |
| :--------- | :----- | :---------------------------------------------- |
| `Ok`       | `bool` | イベントページの作成が成功したかどうか (`true`) |

---

## 💻 コード例

```csharp
using System;
using System.IO;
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

        string eventId = "stage_clear";
        string templateId = "my_app_stage_clear";        
        string bgImagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "clear_bg.png");

        // ローカル背景画像パスを指定してイベントページを作成
        ExternalEventPageResult result = await client.CreateEventPageWithBackgroundImagePathAsync(
            eventId,
            bgImagePath,
            templateId
        );

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("イベントページの作成・保存に成功しました！");
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"作成失敗: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- **自動 Base64 変換**: 指定された `backgroundImagePath` のファイルを非同期で読み込んで Base64 文字列へ変換し、拡張子（`.png`, `.jpg` / `.jpeg`, `.webp`）に応じた ContentType を自動指定してサーバーへ送信します。
- **エラーハンドリング**:
  - 指定パスのファイルが存在しない場合 (`FileNotFoundException`) → `"The background image for the event page could not be found."`
  - フォルダが存在しない場合 (`DirectoryNotFoundException`) → `"The folder containing the background image for event page could not be found."`
  - 画像読み込みエラー (`IOException`) → `"Loading the background image for the event page failed."`
- **`CreateEventPageAsync()` との違い**:
  - `CreateEventPageAsync()`: `ExternalEventPageRequest` オブジェクト（Base64化済み画像データ等）を直接構築して渡す汎用メソッド。
  - `CreateEventPageWithBackgroundImagePathAsync()`: ローカルファイルパスを渡すだけで Base64 エンコード処理まで自動で行う利便性の高いショートカットメソッド。