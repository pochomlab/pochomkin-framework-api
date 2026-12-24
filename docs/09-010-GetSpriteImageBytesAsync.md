# `GetSpriteImageBytesAsync`

ポチョム菌のドットスプライト画像（`sprite.png`）のバイナリデータ（`byte[]`）を取得します。

---

## 📌 メソッド仕様

```csharp
public Task<byte[]?> GetSpriteImageBytesAsync()
```

* **対応HTTPエンドポイント**: `GET /external/image/sprite?app_id={app_id}`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし（`PochomkinClient` インスタンス生成時に指定した `AppId` が自動的にクエリ文字列へ設定されます）

---

## 📤 戻り値

| 型              | 説明                                                                                                                                  |
| :-------------- | :------------------------------------------------------------------------------------------------------------------------------------ |
| `Task<byte[]?>` | ドットスプライト画像（PNG形式）のバイト配列。取得失敗時（セーブデータ未読み込み、画像未存在、通信エラー等）は **`null`** を返します。 |

---

## 💻 コード例

### C# / .NET 汎用例（ファイル保存など）

```csharp
using System;
using System.IO;
using System.Threading.Tasks;
using PochomLab.PochomkinApi;

class Program
{
    static async Task Main(string[] args)
    {
        string appId = "my-app";
        using var client = new PochomkinClient("http://localhost:8000", appId);

        // スプライト画像のバイナリを取得
        byte[]? imageBytes = await client.GetSpriteImageBytesAsync();

        if (imageBytes != null && imageBytes.Length > 0)
        {
            string savePath = "pochom_sprite.png";
            await File.WriteAllBytesAsync(savePath, imageBytes);
            Console.WriteLine($"スプライト画像を保存しました: {savePath} ({imageBytes.Length} bytes)");
        }
        else
        {
            Console.WriteLine("スプライト画像の取得に失敗しました。");
        }
    }
}
```

### Unity での画像ロード＆表示例 (`Texture2D` / `Sprite`)

```csharp
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using PochomLab.PochomkinApi;

public class PochomSpriteViewer : MonoBehaviour
{
    [SerializeField] private Image targetImageUI;

    public async Task LoadSpriteAsync(PochomkinClient client)
    {
        byte[]? imageBytes = await client.GetSpriteImageBytesAsync();

        if (imageBytes != null && imageBytes.Length > 0)
        {
            // バイト配列から Texture2D を生成
            Texture2D texture = new Texture2D(2, 2);
            if (texture.LoadImage(imageBytes))
            {
                // UI Image 用に Sprite を作成して割り当て
                Sprite sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );
                targetImageUI.sprite = sprite;
                Debug.Log("ポチョム菌のスプライト表示に成功しました！");
            }
        }
        else
        {
            Debug.LogWarning("スプライト画像の取得に失敗しました。");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります（未準備・未ロード時はレスポンスエラーとなり `null` が返されます）。
- サーバー側（`app/external/images.py`）では、ロード中のセーブデータ内の `EPUB/egg_data/sprite.png` ファイルを参照して読み込みます。
- 返却されるバイナリは通常 **PNG 形式**（`media_type="image/png"`）です。