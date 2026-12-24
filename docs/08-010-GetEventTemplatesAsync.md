# `GetEventTemplatesAsync`

サーバー上に登録されている利用可能なイベントページのレイアウトテンプレートIDの一覧を取得します。

---

## 📌 メソッド仕様

```csharp
public async Task<GetEventTemplatesResult> GetEventTemplatesAsync()
```

* **対応HTTPエンドポイント**: `GET /external/event/templates`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし

---

## 📤 戻り値: `GetEventTemplatesResult`

| プロパティ | 型                           | 説明                                                          |
| :--------- | :--------------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`            | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `GetEventTemplatesResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                     | 処理結果メッセージ（成功時は `"Event templates retrieved."`） |

### 🔍 `GetEventTemplatesResponse` の構造

| プロパティ    | 型             | 説明                                                                          |
| :------------ | :------------- | :---------------------------------------------------------------------------- |
| `Ok`          | `bool`         | テンプレート一覧の取得が成功したかどうか (`true`)                             |
| `TemplateIDs` | `List<string>` | 利用可能なテンプレートIDのリスト（例: `["default", "growth", "growth_max"]`） |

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

        // 利用可能なイベントテンプレート一覧を取得
        GetEventTemplatesResult result = await client.GetEventTemplatesAsync();

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("--- 利用可能なイベントテンプレート一覧 ---");
            foreach (string templateId in result.Response.TemplateIDs)
            {
                Console.WriteLine($"- {templateId}");
            }
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"テンプレート一覧の取得失敗: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- ポチョム菌の物語（EPUB）にイベントページを追加・生成する際、文字の位置や背景画像・吹き出しのレイアウトを決定する `template_id`（デフォルトは `"default"`）を指定します。本メソッドで事前に使用可能なテンプレートID群を確認できます。
- 返却される `TemplateIDs` は、サーバーの `templates` フォルダ内に配置されているテンプレート設定ファイル（例: `default.yaml`, `growth.yaml`）の `id` プロパティに基づいて一覧表示されます。
- アプリ独自のカスタムテンプレートを作成したい場合は、対となる **`UploadEventTemplateAsync()`** を使って新しい `.yaml` テンプレートファイルをアップロードできます。