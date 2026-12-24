# `AddExtendedValuesAsync`

外部アプリケーションが定義・登録した拡張パラメータ（数値型）の値に対して加算・減算（増減操作）を行います。

---

## 📌 メソッド仕様

```csharp
public async Task<AddExtendedValuesResult> AddExtendedValuesAsync(Dictionary<string, double> values)
```

* **対応HTTPエンドポイント**: `POST /external/status/extended/add`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名   | 型                           | 必須  | 説明                                                                                                                    |
| :------- | :--------------------------- | :---: | :---------------------------------------------------------------------------------------------------------------------- |
| `values` | `Dictionary<string, double>` |   ○   | 加減算したい拡張パラメータのパスと変化量（delta）のマップ（例: `"abilities.hp" => 1.0`, `"abilities.str" => 0.5` など） |

※ `AppId` については、`PochomkinClient` インスタンス生成時に指定した ID が自動的にリクエストへ設定されます。

---

## 📤 戻り値: `AddExtendedValuesResult`

| プロパティ | 型                           | 説明                                                          |
| :--------- | :--------------------------- | :------------------------------------------------------------ |
| `State`    | `ConnectionState`            | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `AddExtendedValuesResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                     | 処理結果メッセージ                                            |

### 🔍 `AddExtendedValuesResponse` の構造

| プロパティ     | 型             | 説明                                                                     |
| :------------- | :------------- | :----------------------------------------------------------------------- |
| `Ok`           | `bool`         | 加算・減算処理が正常に実行されたか (`true`)                              |
| `MissingPaths` | `List<string>` | セーブデータ内に存在しなかった（適用できなかった）パラメータパスのリスト |

---

## 💻 コード例

```csharp
using System;
using System.Collections.Generic;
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

        // 拡張パラメータの変化量（増減値）を指定
        var deltas = new Dictionary<string, double>
        {
            { "abilities.hp", 1.0 },   // HP  +1
            { "abilities.str", 0.5 }   // STR +0.5
        };

        // 拡張パラメータの加減算を実行
        AddExtendedValuesResult result = await client.AddExtendedValuesAsync(deltas);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("拡張パラメータの加減算に成功しました！");
        }
        else if (result.Response?.MissingPaths.Count > 0)
        {
            Console.WriteLine("以下のパスは未定義または非数値型のため適用できませんでした:");
            foreach (var path in result.Response.MissingPaths)
            {
                Console.WriteLine($"  - {path}");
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
- 本APIを実行するには、事前に `PrepareSessionAsync` や `ResumeSessionAsync` で外部連携セッションを開始しておく必要があります（未準備の場合は `ok = false` となり `MSG.ExternalSessionNotPrepared` メッセージが返されます）。
- 加減算の対象となるのは `PrepareSessionAsync` 等で数値型（`int` または `float`）として定義登録された拡張パラメータのみです。未定義のパスや文字列型/真偽値型のパスを指定した場合は適用されず、`MissingPaths` に含まれて返却されます。
- 加算後の値はサーバー側で定義された範囲（`min` / `max`）内に自動的にクランプ（`clamp_value`）されます。