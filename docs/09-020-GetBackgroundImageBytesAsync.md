# `GetBackgroundImageBytesAsync`

現在ロードされているセーブデータの背景画像（`background.png`）のバイナリデータ（`byte[]`）を取得します。

---

## 📌 メソッド仕様

```csharp
public Task<byte[]?> GetBackgroundImageBytesAsync()
```

* **対応HTTPエンドポイント**: `GET /external/image/background?app_id={app_id}`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

なし（`PochomkinClient` インスタンス生成時に指定した `AppId` が自動的にクエリ文字列へ設定されます）

---

## 📤 戻り値

| 型              | 説明                                                                                                                          |
| :-------------- | :---------------------------------------------------------------------------------------------------------------------------- |
| `Task<byte[]?>` | 背景画像（PNG形式）のバイト配列。取得失敗時（セーブデータ未読み込み、背景画像未存在、通信エラー等）は **`null`** を返します。 |

---

## 💻 コード例

### C# / .NET 汎用例（ローカルファイル保存など）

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

        // 背景画像のバイナリを取得
        byte[]? imageBytes = await client.GetBackgroundImageBytesAsync();

        if (imageBytes != null && imageBytes.Length > 0)
        {
            string savePath = "pochom_background.png";
            await File.WriteAllBytesAsync(savePath, imageBytes);
            Console.WriteLine($"背景画像を保存しました: {savePath} ({imageBytes.Length} bytes)");
        }
        else
        {
            Console.WriteLine("背景画像の取得に失敗しました（未存在またはセッション未準備）。");
        }
    }
}
```

### Unity での背景画像ロード＆UI描画例

```csharp
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using PochomLab.PochomkinApi;

public class PochomBackgroundViewer : MonoBehaviour
{
    [SerializeField] private RawImage targetBackgroundUI;

    public async Task LoadBackgroundAsync(PochomkinClient client)
    {
        byte[]? imageBytes = await client.GetBackgroundImageBytesAsync();

        if (imageBytes != null && imageBytes.Length > 0)
        {
            Texture2D texture = new Texture2D(2, 2);
            if (texture.LoadImage(imageBytes))
            {
                targetBackgroundUI.texture = texture;
                Debug.Log("背景画像の読み込み・表示に成功しました！");
            }
        }
        else
        {
            Debug.LogWarning("背景画像の取得に失敗しました。");
        }
    }
}
```

---

## ⚠️ 注意事項・備考
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります。
- サーバー側（`app/external/images.py`）では、現在アクティブなセーブデータ内の `EPUB/egg_data/background.png` ファイルを参照して読み込み・返却を行います。
- ポチョム菌の背景画像を自作ゲームやデスクトップアプリのステージ背景・UI背景として同期表示したい場合に活用できます。