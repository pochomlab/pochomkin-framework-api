# `PrepareSessionAsync`

外部アプリケーション専用の拡張パラメータを定義・初期化し、連携セッションの準備を行います。

---

## 📌 メソッド仕様

```csharp
public async Task<PrepareSessionResult> PrepareSessionAsync(PrepareSessionRequest request)
```

* **対応HTTPエンドポイント**: `POST /external/prepare`
* **非同期通信**: 対応 (`async / await`)

---

## 📥 パラメータ（引数）

| 引数名    | 型                      | 必須  | 説明                                                         |
| :-------- | :---------------------- | :---: | :----------------------------------------------------------- |
| `request` | `PrepareSessionRequest` |   ○   | セッションの準備要求情報（アプリ情報、要求パラメータリスト） |

### 🔍 `PrepareSessionRequest` の構造

| プロパティ       | 型                    | 必須  | 説明                                                                                   |
| :--------------- | :-------------------- | :---: | :------------------------------------------------------------------------------------- |
| `AppId`          | `string`              |   ○   | アプリケーション識別子（未指定時は `PochomkinClient` 生成時の `AppId` が使用されます） |
| `AppName`        | `string`              |  －   | アプリケーションの表示名（省略時は `AppId` と同値）                                    |
| `RequiredParams` | `List<RequiredParam>` |   ○   | 外部アプリが定義・使用したい拡張パラメータのリスト                                     |

#### 🔍 `RequiredParam` の構造

| プロパティ | 型        | 必須  | 説明                                                |
| :--------- | :-------- | :---: | :-------------------------------------------------- |
| `Path`     | `string`  |   ○   | パス名（例: `"abilities.hp"`）                      |
| `Label`    | `string`  |  －   | 表示名（管理画面やUI表示用）                        |
| `Type`     | `string`  |   ○   | データ型 (`"int"`, `"float"`, `"string"`, `"bool"`) |
| `Min`      | `double?` |  －   | 数値型の場合の最小値（任意）                        |
| `Max`      | `double?` |  －   | 数値型の場合の最大値（任意）                        |
| `Value`    | `object?` |  －   | 初期値                                              |

---

## 📤 戻り値: `PrepareSessionResult`

| プロパティ | 型                        | 説明                                                          |
| :--------- | :------------------------ | :------------------------------------------------------------ |
| `State`    | `ConnectionState`         | 接続状態 (`Ready`, `NotRunning`, `Error`)                     |
| `Response` | `PrepareSessionResponse?` | サーバーからの応答（`State == ConnectionState.Ready` 時のみ） |
| `Message`  | `string`                  | 処理結果メッセージ                                            |

### 🔍 `PrepareSessionResponse` の構造


| プロパティ   | 型             | 説明                                                           |
| :----------- | :------------- | :------------------------------------------------------------- |
| `Ok`         | `bool`         | 処理が正常に実行されたか (`true`)                              |
| `Conflicted` | `List<string>` | 登録に失敗した（既に存在していて型違い）パラメータパスのリスト |

---

## 💻 コード例

```csharp
using System;
using System.Collections.Generic;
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

        var request = new PrepareSessionRequest
        {
            AppId = appId,
            AppName = "マイアプリ",
            RequiredParams = new List<RequiredParam>
            {
                // abilities
                new RequiredParam
                {
                    Path = "abilities.hp",
                    Label = "HP",
                    Description = "体力。",
                    Type = "float",
                    Min = 0.0,
                    Max = 255.0,
                    Value = 20.0
                },
                new RequiredParam
                {
                    Path = "abilities.str",
                    Label = "STR",
                    Description = "力。",
                    Type = "float",
                    Min = 0.0,
                    Max = 255.0,
                    Value = 12.0
                },
                // personality
                new RequiredParam
                {
                    Path = "personality.archetype",
                    Label = "性格タイプ",
                    Description = "ポチョム菌の基本性格。",
                    Type = "string",
                    Value = "gentle"
                },
                // traits
                new RequiredParam
                {
                    Path = "traits.curiosity",
                    Label = "好奇心",
                    Description = "調べる・近づく・きょろきょろ。",
                    Type = "float",
                    Min = 0.0,
                    Max = 100.0,
                    Value = 50.0
                }                               
            }
        };

        // セッション準備 & 拡張パラメータ定義
        PrepareSessionResult result = await client.PrepareSessionAsync(request);

        if (result.State == ConnectionState.Ready && result.Response?.Ok == true)
        {
            Console.WriteLine("セッション準備成功！");
        }
        else if (result.State == ConnectionState.NotRunning)
        {
            Console.WriteLine("サーバーが起動していません。");
        }
        else if(result.State == ConnectionState.Error && result.Response?.Conflicted.Count > 0)
        {
            Console.WriteLine("拡張パラメータがコンフリクトしました。");
        }
        else
        {
            Console.WriteLine($"エラー");
        }
    }
}
```

---

## ⚠️ 注意事項・備考

- 外部アプリの初回プレイ時に呼び出します。
- 独自のデータ（HP、STR、属性など）をポチョム菌のセーブデータ内に永続化する必要がある場合は、`RequiredParams` に永続化したいデータを登録して連携開始時に呼び出します。
- 登録された拡張パラメータは、セーブデータ内の `save.yaml` に保存・永続化されます。

- 指定した `paths` の中に 1 つでも既存パラメータと 型が一致しないキーが含まれている場合、サーバーは `ok = false` と衝突パスの一覧（`Conflicted`）を返します。
- 共有したいパラメータは、汎用的なパス名（例: abilities.hp）を使用してください。既存の型と一致する場合は安全に共有できます。
- 他アプリと共有したくない独自パラメータを定義する場合のみ、アプリ固有の接頭辞（例: myapp.score）を付けてください。