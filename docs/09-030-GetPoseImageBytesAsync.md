# `GetPoseImageBytesAsync`

ポチョム菌の指定したポーズ・表情（通常・笑顔・困り顔・食事中・睡眠中など）の画像バイナリデータ（`byte[]`）を取得します。

---

## 📌 メソッド仕様

```csharp
public Task<byte[]?> GetPoseImageBytesAsync(string poseName)
```

* **対応HTTPエンドポイント**: `GET /external/image/pose/{pose_name}?app_id={app_id}`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名     | 型       | 必須  | 説明                                                                                                             |
| :--------- | :------- | :---: | :--------------------------------------------------------------------------------------------------------------- |
| `poseName` | `string` |   ○   | 取得したいポーズ識別名（例: `"normal"`, `"smile"`, `"eating"` など）。`PoseNames` 定数クラスの利用を推奨します。 |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が自動的にクエリ文字列へ設定されます。

---

## 📤 戻り値

| 型              | 説明                                                                                                                                          |
| :-------------- | :-------------------------------------------------------------------------------------------------------------------------------------------- |
| `Task<byte[]?>` | 指定したポーズの画像（PNG形式）のバイト配列。取得失敗時（セーブデータ未読み込み、指定ポーズの未存在、通信エラー等）は **`null`** を返します。 |

---

## 🎭 指定可能なポーズ名（`PoseNames`）

`PochomLab.PochomkinApi.Constants.PoseNames` 定数クラスに定義されている以下の文字列を指定できます。

| 定数名 (`PoseNames.xxx`) | 文字列値      | 説明          |
| :----------------------- | :------------ | :------------ |
| `PoseNames.Normal`       | `"normal"`    | 通常ポーズ    |
| `PoseNames.Smile`        | `"smile"`     | 笑顔 / 喜び   |
| `PoseNames.Confused`     | `"confused"`  | 困り顔 / 混乱 |
| `PoseNames.Angry`        | `"angry"`     | 怒り          |
| `PoseNames.Sad`          | `"sad"`       | 悲しみ        |
| `PoseNames.Surprised`    | `"surprised"` | 驚き          |
| `PoseNames.Eating`       | `"eating"`    | 食事中        |
| `PoseNames.Sleeping`     | `"sleeping"`  | 睡眠中        |
| `PoseNames.Thinking`     | `"thinking"`  | 考え中        |
| `PoseNames.Dizzy`        | `"dizzy"`     | 目をまわす    |

---

## 💻 コード例

### C# / .NET 汎用例（ローカルファイル保存など）

```csharp
using System;
using System.IO;
using System.Threading.Tasks;
using PochomLab.PochomkinApi;
using PochomLab.PochomkinApi.Constants;

class Program
{
    static async Task Main(string[] args)
    {
        string appId = "my-app";
        using var client = new PochomkinClient("http://localhost:8000", appId);

        // 笑顔ポーズの画像バイナリを取得
        byte[]? imageBytes = await client.GetPoseImageBytesAsync(PoseNames.Smile);

        if (imageBytes != null && imageBytes.Length > 0)
        {
            string savePath = "pochom_smile.png";
            await File.WriteAllBytesAsync(savePath, imageBytes);
            Console.WriteLine($"ポーズ画像を保存しました: {savePath} ({imageBytes.Length} bytes)");
        }
        else
        {
            Console.WriteLine("ポーズ画像の取得に失敗しました。");
        }
    }
}
```

### Unity でのポーズ画像動的ロード＆UI表示例

```csharp
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using PochomLab.PochomkinApi;
using PochomLab.PochomkinApi.Constants;

public class PochomPoseViewer : MonoBehaviour
{
    [SerializeField] private Image characterImageUI;

    public async Task DisplayPoseAsync(PochomkinClient client, string poseName)
    {
        byte[]? imageBytes = await client.GetPoseImageBytesAsync(poseName);

        if (imageBytes != null && imageBytes.Length > 0)
        {
            Texture2D texture = new Texture2D(2, 2);
            if (texture.LoadImage(imageBytes))
            {
                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );
                characterImageUI.sprite = sprite;
                Debug.Log($"ポーズ [{poseName}] の表示に成功しました！");
            }
        }
        else
        {
            Debug.LogWarning($"ポーズ [{poseName}] の取得に失敗しました。");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります。
- サーバー側（`app/external/images.py`）では、現在アクティブなセーブデータ内の `EPUB/egg_data/poses/pose-xxx.png` ファイルを参照して画像データを読み込みます。
- `GetStateAsync()` の戻り値に含まれる `Status.Mood` や `Status.State`（`eat`, `sleep` など）と組み合わせることで、現在のステータスに連動したリアルタイムなキャラクター描写を行えます。