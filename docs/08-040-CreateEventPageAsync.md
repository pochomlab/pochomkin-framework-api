# `CreateEventPageAsync`

ポチョム菌の成長物語（EPUB）に挿入する新しいイベントページ画像を、リクエストオブジェクト（Base64エンコード済み画像データや本文テキスト）を直接指定して生成・追加します。

---

## 📌 メソッド仕様

```csharp
public async Task<ExternalEventPageResult> CreateEventPageAsync(ExternalEventPageRequest request)
```

* **対応HTTPエンドポイント**: `POST /external/event/page`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名    | 型                         | 必須  | 説明                                 |
| :-------- | :------------------------- | :---: | :----------------------------------- |
| `request` | `ExternalEventPageRequest` |   ○   | イベントページの生成情報オブジェクト |

### 🔍 `ExternalEventPageRequest` の構造

| プロパティ   | 型            | 必須  | デフォルト値 | 説明                                                                                   |
| :----------- | :------------ | :---: | :----------: | :------------------------------------------------------------------------------------- |
| `AppId`      | `string`      |   ○   |     `""`     | アプリケーション識別子（未指定時は `PochomkinClient` 生成時の `AppId` が使用されます） |
| `EventId`    | `string`      |   ○   |     `""`     | イベント識別子（生成されるページ画像ID等の作成に使用）                                 |
| `TemplateId` | `string`      |  －   | `"default"`  | 使用するレイアウトテンプレートのID（`GetEventTemplatesAsync` で取得可能なID）          |
| `Background` | `EventImage?` |  －   |    `null`    | 背景画像データ（`null` の場合はテンプレート標準の背景画像が使用されます）              |

#### 🔍 `EventImage` の構造（背景画像データ指定時）

| プロパティ    | 型       | 必須  | デフォルト値  | 説明                                                               |
| :------------ | :------- | :---: | :-----------: | :----------------------------------------------------------------- |
| `FileName`    | `string` |   ○   |     `""`      | 画像のファイル名（例: `"bg_stage1.png"`）                          |
| `ContentType` | `string` |  －   | `"image/png"` | 画像の MIME タイプ (`"image/png"`, `"image/jpeg"`, `"image/webp"`) |
| `Data`        | `string` |   ○   |     `""`      | Base64 エンコードされた画像バイナリ文字列                          |

#### 🔍 `EventText` の構造

| プロパティ | 型       | 必須  | デフォルト値 | 説明                                           |
| :--------- | :------- | :---: | :----------: | :--------------------------------------------- |
| `Message`  | `string` |   ○   |     `""`     | イベントページ上に描画・表示するメッセージ本文 |

---

## 📤 戻り値: `ExternalEventPageResult`

| プロパティ | 型                           | 説明                                                               |
| :--------- | :--------------------------- | :----------------------------------------------------------------- |
| `State`    | `ConnectionState`            | 接続状態 (`Ready`, `NotRunning`, `Error`)                          |
| `Response` | `ExternalEventPageResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ）      |
| `Message`  | `string`                     | 処理結果メッセージ（成功時は `"Event page creation Successful."`） |

### 🔍 `ExternalEventPageResponse` の構造

| プロパティ | 型     | 説明                                                                             |
| :--------- | :----- | :------------------------------------------------------------------------------- |
| `Ok`       | `bool` | イベントページの作成・EPUB（`book_toc.yaml`）への挿入が成功したかどうか (`true`) |

---

## 💻 コード例

```csharp
using System;
using System.IO;
using System.Threading.Tasks;
using PochomLab.PochomkinApi;
using PochomLab.PochomkinApi.Definitions;
using PochomLab.PochomkinApi.Messages;
using PochomLab.PochomkinApi.Models;

class Program
{
    static async Task Main(string[] args)
    {
        string appId = "my-app";
        using var client = new PochomkinClient("http://localhost:8000", appId);

        // 背景画像を Base64 にエンコード
        string bgFilePath = "Assets/event_bg.png";
        byte[] bgBytes = await File.ReadAllBytesAsync(bgFilePath);
        string base64Data = Convert.ToBase64String(bgBytes);

        // リクエストオブジェクトの構築
        var request = new ExternalEventPageRequest
        {
            AppId = appId,
            EventId = "boss_defeated",
            TemplateId = "default",
            Background = new EventImage
            {
                FileName = Path.GetFileName(bgFilePath),
                ContentType = "image/png",
                Data = base64Data
            }
        };

        // イベントページの作成
        ExternalEventPageResult result = await client.CreateEventPageAsync(request);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("新しいイベントページが物語（EPUB）に追加されました！");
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
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります（未準備の場合はエラーとなります）。
- **EPUB 目次更新 (`book_toc.yaml`)**:
  - ページ画像が生成されると、セーブデータ内の `EPUB/images/` に画像（`.png`）が保存され、`book_toc.yaml` の裏表紙直前にイベントページとして自動追加されます。
- **ローカルファイルパスから直接作成したい場合**:
  - 画像ファイルの読み込みと Base64 化を自動化したい場合は、ショートカットメソッド **`CreateEventPageWithBackgroundImagePathAsync()`** を使用する方が簡潔に記述できます。