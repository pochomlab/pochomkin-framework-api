
# ポチョム菌フレームワークAPI (Pochomkin Framework API)


## 🌐 概要(Overview)

- 本APIは、**AIポチョム菌コア**（`FastAPIサーバー`）と外部アプリケーションを接続するための公式クライアントライブラリです。

- 外部アプリケーション（**Unityゲーム**、**デスクトップアプリ**、**C#スクリプト等**）から `REST API` を通じて AIポチョム菌と通信・連携を行うための機能を提供します。

- 本ライブラリを使用することで、ポチョム菌のリアルタイムステータス取得・更新、アプリ独自の拡張パラメータの動的定義、画像の取得、お世話アクションの実行、物語(EPUB)イベントページの生成、非同期LLMジョブの発行などを簡単に実装できます。

<details open>
<summary>目次</summary>

- [✨ 主な機能 (Key Features)](#feature)
- [📁 ディレクトリ構成 (Directory Structure)](#directory)
- [🚀 セットアップと使い方 (Installation & Usage)](#setup)
- [🛠️ 開発環境 & 検証端末 (Environment & Tested Devices)](#dev-env)
- [📚 APIリファレンス (API Reference)](#reference)
- [📜 ライセンス & クレジット (License & Credits)](#credits)

</details>

<a id="feature"></a>

## ✨ 主な機能 (Key Features)

- **ステータス同期 & 拡張パラメータ管理**
満腹度・スタミナ・信頼度などの基本パラメータの取得・操作に加え、外部アプリ側で独自の「拡張パラメータ」を定義・永続化できます。

- **画像取得 (キャラクタードット / ポーズ / 背景)**  
キャラクターのドット画像、ポーズ画像、背景画像を外部アプリから取得できます。

- **イベントページ生成**
外部アプリでのプレイ体験やイベントを、ポチョム菌の成長物語(EPUB)として新しいページ画像付きで挿入・記録できます。

- **非同期LLMテキスト生成ジョブ**
ポチョム菌の生成AI(`ローカルLLM` / `クラウドAI`)へテキスト生成タスクを非同期ジョブとして登録し、結果を受け取ることができます。

- **外部アクション実行**
食事・睡眠・起床・気分変更(ポーズ変更)などのインタラクションを外部アプリから実行可能です。

- **コアプロセス自動起動・監視**
外部アプリ起動時に AIポチョム菌コア（`FastAPIサーバー`）を自動起動し、終了まで安全に監視します。

<a id="directory"></a>

## 📁 ディレクトリ構成 (Directory Structure)

```text
pochomkin-framework-api
├── docs/                           # APIドキュメント
├── sample/                         # サンプルコード(Visual Studio / Unity)
├── src/
│   ├── Constants/                  # 定数定義 (エラーメッセージ、感情名、ポーズ名等)
│   ├── Definitions/                # 状態定義 (ConnectionState 等)
│   ├── Messages/                   # 外部APIの Request / Response / Result モデル群
│   ├── Models/                     # データ構造定義 (ステータス、成長、パラメータ等)
│   ├── Utils/                      # ユーティリティ (ログ出力 DLog 等)
│   ├── csc.rsp                     # Unity向け応答ファイル
│   ├── PochomkinApi.asmdef         # Unity アセンブリ定義ファイル
│   ├── PochomkinClient.cs          # REST API クライアント本体
│   └── PochomkinCoreProcess.cs     # コアプロセス自動起動・管理クラス
├── LICENSE     　　　　　           # ライセンス情報
└── README.md                       # 本ドキュメント
```

---

<a id="setup"></a>

## 🚀 セットアップと使い方 (Installation & Usage)

### 1. Newtonsoft.Jsonのインストール

- VisualStudio
ツール → NuGetパッケージマネージャー → パッケージの管理 → Newtonsoft.Json 最新の安定板(13.0.4)

- Unity
Window → Package Manager → Install package by name　→ com.unity.nuget.newtonsoft-json

### 2. リポジトリをローカルにクローン

```
C:\source\pochomkin-framework-api
```

### 3. ジャンクションの設定

プロジェクト側から `src/` を参照するためにジャンクションを作成します。

```batch
配置したい場所にプロンプトから移動
cd c:\source\your-project
mklink /J PochomkinFrameworkApi c:\source\pochomkin-framework-api\src
```

### 4. 基本的な使い方コード例

#### Visual Studio
- [ClientForm.cs](./sample/visual-studio/ClientForm.cs)
- [ProcessForm.cs](./sample/visual-studio/ProcessForm.cs)

#### Unity 
- [ClientBehaviour.cs](./sample/unity/ClientBehaviour.cs)
- [ClientBehaviourCoroutine.cs](./sample/unity/ClientBehaviourCoroutine.cs)
- [ProcessBehaviour.cs](./sample/unity/ProcessBehaviour.cs)
- [ProcessBehaviourCoroutine.cs](./sample/unity/ProcessBehaviourCoroutine.cs)

### 5. Unity での asmdef の扱い

プロジェクトで `Assembly Definition` を使用している場合は、プロジェクトの `Assembly Definition` に `PochomkinFrameworkApi.asmdef` を追加します。  

使用していない場合は削除して問題ありません。

<a id="dev-env"></a>

## 🛠️ 開発環境 & 検証端末 (Environment & Tested Devices)

### 開発環境

- Visual Studio(C# 10 対応版)
- Unity 2023.1.22f1 LTS
- C# バージョン 10.0

### 動作確認・実機検証端末

- Oppo Reno5 A (Android 12相当)
- Xiaomi 12T Pro (Android 14相当)

<a id="reference"></a>

## 📚 APIリファレンス (API Reference)

[エンドポイント一覧](./docs/00-010-EndpointSummary.md)  
[エラーコード一覧](./docs/00-020-ErrorCode.md)  

`PochomkinClient` クラスが提供する主要なメソッド一覧です。

### 起動・終了

- [CheckReadyAsync](./docs/01-010-CheckReadyAsync.md)
サーバーの動作状態およびモード(`web`/`core`)を確認します。

- [QuitCoreAsync](./docs/01-020-QuitCoreAsync.md)
コアサーバー（`ai-pochomkin-core.exe` 等）に対して、安全な終了（シャットダウン）リクエストを送信します。

### バージョン情報

- [GetVersionAsync](./docs/02-010-GetVersionAsync.md)
AIポチョム菌サーバーのバージョン情報（バージョン番号、ビルド番号、アプリケーション名）を取得します。


### 初期化（セッション操作）

- [GetLibraryBooksAsync](./docs/03-010-GetLibraryBooksAsync.md)
AIポチョム菌サーバーに登録されているライブラリ本（専用EPUBデータ）の一覧を取得します。

- [CreateBookSaveAsync](./docs/03-020-CreateBookSaveAsync.md)
指定したライブラリ本（EPUB）をもとに、新しい育成を開始するためのセーブデータ（プレイ領域）を作成・初期化します。

- [GetBookSavesAsync](./docs/03-030-GetBookSavesAsync.md)
サーバー上に保存されている既存のセーブデータ（プレイ領域）の一覧を取得します。

- [UploadBookAsync](./docs/03-040-UploadBookAsync.md)
指定されたローカルの専用EPUBファイルをサーバーへアップロードし、ライブラリまたはプレイ領域に追加・インストールします。

- [LoadPlaySaveAsync](./docs/03-050-LoadPlaySaveAsync.md)
指定したセーブデータ（プレイ領域）をアクティブな状態としてサーバーに読み込み（ロード）します。

- [CheckStatusAsync](./docs/03-060-CheckStatusAsync.md)
外部連携向けにサーバーの起動状態およびセーブデータ（プレイデータ）のロード状況を確認します。

- [CheckPlayedAsync](./docs/03-070-CheckPlayedAsync.md)
現在のアプリケーション（`AppId`）が、ロード中のセーブデータにおいて過去に連携・プレイされた履歴があるかを確認します。

- [PrepareSessionAsync](./docs/03-080-PrepareSessionAsync.md)
外部アプリケーション専用の拡張パラメータを定義・初期化し、連携セッションの準備を行います。

- [ResumeSessionAsync](./docs/03-090-ResumeSessionAsync.md)
過去に `PrepareSessionAsync` 等で定義・登録済みの拡張パラメータ構造を指定し、外部アプリケーションの連携セッションを再開（アクティブ化）します。

- [ExportPlayDataAsync](./docs/03-100-ExportPlayDataAsync.md)
現在ロードされているセーブデータ（プレイ領域）から、専用EPUBファイルを書き出してサーバー上に保存します。

### ステータス取得

- [GetStateAsync](./docs/04-010-GetStateAsync.md)
現在アクティブになっているポチョム菌の全体ステータス（バイタリティ・感情・成長状態・システム状態）を取得します。

- [GetStandardDefinitionsAsync](./docs/04-020-GetStandardDefinitionsAsync.md)
ポチョム菌の標準パラメータ（バイタリティ・感情系など）の定義情報（表示ラベル・説明テキスト・データ型・最小値/最大値）を取得します。

- [GetExtendedDefinitionsAsync](./docs/04-030-GetExtendedDefinitionsAsync.md)
外部アプリケーションが `PrepareSessionAsync` などで定義・登録した拡張パラメータの定義情報（表示ラベル・説明テキスト・データ型・最小値/最大値）を取得します。

- [GetValuesAsync](./docs/04-040-GetValuesAsync.md)
指定したパラメータパス（標準パラメータ・拡張パラメータ問わず）の現在の値を一括取得します。

- [GetGrowthAsync](./docs/04-050-GetGrowthAsync.md)
ポチョム菌の現在の成長状態（マイセルリンク蓄積値・成長段階ID）および定義されている全成長段階のリスト（名前、表示ラベル、基準値）を取得します。

### パラメーター更新

- [UpdateExternalValuesAsync](./docs/05-010-UpdateExternalValuesAsync.md)
指定したパラメータパス（主に拡張パラメータ）の値を、指定した新しい値で上書き更新します。

### パラメーター加減算

- [AddStandardValuesAsync](./docs/06-010-AddStandardValuesAsync.md)
ポチョム菌の標準パラメータ（満腹度・スタミナ・信頼度・ストレスなど）の値に対して加算・減算（増減操作）を行います。

- [AddExtendedValuesAsync](./docs/06-020-AddExtendedValuesAsync.md)
外部アプリケーションが定義・登録した拡張パラメータ（数値型）の値に対して加算・減算（増減操作）を行います。

### アクション実行

- [SaveAsync](./docs/07-010-SaveAsync.md)
現在ロードされているポチョム菌のセーブデータ（生命パラメータ・外部拡張パラメータ等）を、即座にディスク（`data/play/`）へ手動保存（セーブ）します。

- [EatAsync](./docs/07-020-EatAsync.md)
外部アプリケーションからポチョム菌に食事を与えるアクション（食事処理）を開始します。

- [SleepAsync](./docs/07-030-SleepAsync.md)
ポチョム菌を睡眠状態（すいみんモード）にするアクション（睡眠処理）を実行します。

- [WakeupAsync](./docs/07-040-WakeupAsync.md)
ポチョム菌を睡眠状態（すいみんモード）から起床・活動状態（通常モード）に復帰させるアクション（起床処理）を実行します。

- [MoodAsync](./docs/07-050-MoodAsync.md)
ポチョム菌の気分（表情・ポーズ）を外部アプリケーションから一時的・明示的に変更・指定します。


### イベント

- [GetEventTemplatesAsync](./docs/08-010-GetEventTemplatesAsync.md)
サーバー上に登録されている利用可能なイベントページのレイアウトテンプレートIDの一覧を取得します。

- [UploadEventTemplateAsync](./docs/08-020-UploadEventTemplateAsync.md)
ローカル上のイベントテンプレートファイル（`.yaml`）をサーバーにアップロードし、カスタムのレイアウトテンプレートとして登録します。

- [CreateEventPageWithBackgroundImagePathAsync](./docs/08-030-CreateEventPageWithBackgroundImagePathAsync.md)
ローカルの背景画像ファイルのパスを指定して、ポチョム菌の物語（EPUB）に挿入する新しいイベントページを生成・追加します。

- [CreateEventPageAsync](./docs/08-040-CreateEventPageAsync.md)
ポチョム菌の成長物語（EPUB）に挿入する新しいイベントページ画像を、リクエストオブジェクト（Base64エンコード済み画像データや本文テキスト）を直接指定して生成・追加します。

### 画像取得

- [GetSpriteImageBytesAsync](./docs/09-010-GetSpriteImageBytesAsync.md)
ポチョム菌のドットスプライト画像（`sprite.png`）のバイナリデータ（`byte[]`）を取得します。

- [GetBackgroundImageBytesAsync](./docs/09-020-GetBackgroundImageBytesAsync.md)
現在ロードされているセーブデータの背景画像（`background.png`）のバイナリデータ（`byte[]`）を取得します。

- [GetPoseImageBytesAsync](./docs/09-030-GetPoseImageBytesAsync.md)
ポチョム菌の指定したポーズ・表情（通常・笑顔・困り顔・食事中・睡眠中など）の画像バイナリデータ（`byte[]`）を取得します。

### 生成AI連携

- [CreateLlmJobAsync](./docs/10-010-CreateLlmJobAsync.md)
ポチョム菌のバックエンド側で設定されている生成AI（`ローカルLLM`または`クラウド型Gemini API`）に対して、テキスト生成タスクを非同期ジョブとして発行します。

- [GetLlmJobAsync](./docs/10-020-GetLlmJobAsync.md)
`CreateLlmJobAsync` で発行した非同期生成AI（LLM）ジョブの処理状況（ステータス）および生成されたテキスト結果を取得します。

- [DeleteLlmJobAsync](./docs/10-030-DeleteLlmJobAsync.md)
サーバーメモリ上に保持されている指定した非同期LLM（生成AI）ジョブのデータおよび実行結果を明示的に削除・破棄します。

---

<a id="credits"></a>

## 📜 ライセンス & クレジット (License & Credits)

**Developer / Publisher**  
PochomLab

**License**  
MIT License（詳細は [LICENSE](./LICENSE) を参照）  

**Copyright**  
© PochomLab — All rights reserved.
