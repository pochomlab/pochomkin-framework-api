# `UploadEventTemplateAsync`

ローカル上のイベントテンプレートファイル（`.yaml`）をサーバーにアップロードし、カスタムのレイアウトテンプレートとして登録します。

---

## 📌 メソッド仕様

```csharp
public async Task<UploadEventTemplateResult> UploadEventTemplateAsync(string yamlPath)
```

* **対応HTTPエンドポイント**: `POST /external/event/templates/upload` (multipart/form-data)
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名     | 型       | 必須  | 説明                                                                                                 |
| :--------- | :------- | :---: | :--------------------------------------------------------------------------------------------------- |
| `yamlPath` | `string` |   ○   | アップロードするローカルのテンプレートYAMLファイルのパス（例: `"C:/MyTemplates/custom_event.yaml"`） |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が自動適用されます。

---

## 📤 戻り値: `UploadEventTemplateResult`

| プロパティ | 型                             | 説明                                                                 |
| :--------- | :----------------------------- | :------------------------------------------------------------------- |
| `State`    | `ConnectionState`              | 接続状態 (`Ready`, `NotRunning`, `Error`)                            |
| `Response` | `UploadEventTemplateResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ）        |
| `Message`  | `string`                       | 処理結果メッセージ（成功時は `"Event template upload successful."`） |

### 🔍 `UploadEventTemplateResponse` の構造

| プロパティ | 型     | 説明                                                            |
| :--------- | :----- | :-------------------------------------------------------------- |
| `Ok`       | `bool` | テンプレートのアップロードおよび登録が成功したかどうか (`true`) |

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

        string yamlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "custom_event.yaml");

        // カスタムイベントテンプレートのアップロード
        UploadEventTemplateResult result = await client.UploadEventTemplateAsync(yamlPath);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("イベントテンプレートのアップロードに成功しました！");
            
            // 利用可能なテンプレート一覧を確認
            var templatesResult = await client.GetEventTemplatesAsync();
            if (templatesResult.Response?.Ok == true)
            {
                Console.WriteLine("登録済みテンプレート一覧:");
                foreach (var templateId in templatesResult.Response.TemplateIDs)
                {
                    Console.WriteLine($"  - {templateId}");
                }
            }
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else
        {
            Console.WriteLine($"アップロード失敗: {result.Message}");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- **ファイル存在チェック**: 指定した `yamlPath` にファイルが存在しない場合、通信を行わずに `EventTemplateFileNotFound`（エラー）を返します。
- **YAMLテンプレートのフォーマット構造**:
  アップロードする `.yaml` ファイル内には、以下の必須セクションが含まれている必要があります:
  - `canvas`（幅・高さ）
  - `background`（背景画像・位置）
  - `character`（キャラクター画像ポーズリスト・位置・拡大率）
  - `message_frame`（メッセージ枠画像・位置）
  - `text`（テキスト配置位置・フォントサイズ・行間・色）
  - `safe_frame`（セーフフレーム画像・位置）
  - `comments`（メッセージ枠内に描画するテキスト文字例）
- アップロードされたテンプレートはサーバー（Web環境またはCore環境）の `templates` フォルダ内にファイル名（`template_id.yaml`）で保存され、後続の `CreateEventPageAsync()` から `template_id` として指定可能になります。
- テンプレート構造の参考として、AIポチョム菌の標準テンプレート（`ai-pochomkin/web/custom/event/templates/default.yaml`）を参照してください。必要なセクション構造や記述形式が確認できます。