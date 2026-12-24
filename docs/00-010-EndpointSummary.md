## 🌐 Endpoint Summary (APIエンドポイント一覧)

### 1. システム・起動管理 (System & Setup)
| Category | Method | Path         | Description                                        | 対応C#メソッド      |
| -------- | :----: | ------------ | -------------------------------------------------- | ------------------- |
| System   |  GET   | `/ready`     | サーバーおよびセーブデータのロード状態・モード確認 | `CheckReadyAsync()` |
| System   |  POST  | `/core/quit` | コアサーバー（exe）の終了リクエスト送信            | `QuitCoreAsync()`   |
| System   |  GET   | `/version`   | フレームワークおよびサーバーのバージョン情報取得   | `GetVersionAsync()` |

### 2. ライブラリ・セーブデータ管理 (Library & Save Data)
| Category | Method | Path            | Description                                | 対応C#メソッド           |
| -------- | :----: | --------------- | ------------------------------------------ | ------------------------ |
| Library  |  GET   | `/books`        | ライブラリ内のEPUB書籍一覧取得             | `GetLibraryBooksAsync()` |
| Save     |  POST  | `/books/saves`  | ライブラリ書籍から新しいセーブデータを作成 | `CreateBookSaveAsync()`  |
| Save     |  GET   | `/books/saves`  | 保存済みセーブデータ一覧の取得             | `GetBookSavesAsync()`    |
| Save     |  POST  | `/books/upload` | 専用EPUBファイルのアップロード・検証       | `UploadBookAsync()`      |
| Save     |  POST  | `/play/load`    | プレイデータ（セーブデータ）のロード       | `LoadPlaySaveAsync()`    |
| Save     |  POST  | `/epub/export`  | 現在のプレイデータをEPUB形式で書き出し     | `ExportPlayDataAsync()`  |

### 3. セッション管理 (External Session)
| Category | Method | Path                        | Description                                | 対応C#メソッド          |
| -------- | :----: | --------------------------- | ------------------------------------------ | ----------------------- |
| Session  |  GET   | `/external/ready`           | 外部連携セッションの準備状況・ロード確認   | `CheckStatusAsync()`    |
| Session  |  GET   | `/external/played/{app_id}` | 該当外部アプリの過去プレイ履歴情報の取得   | `CheckPlayedAsync()`    |
| Session  |  POST  | `/external/prepare`         | 拡張パラメータの初期化・外部セッション開始 | `PrepareSessionAsync()` |
| Session  |  POST  | `/external/resume`          | 登録済み定義による外部セッションの再開     | `ResumeSessionAsync()`  |

### 4. ステータス・パラメータ操作 (Status & Parameters)
| Category | Method | Path                                    | Description                                  | 対応C#メソッド                  |
| -------- | :----: | --------------------------------------- | -------------------------------------------- | ------------------------------- |
| Status   |  GET   | `/state`                                | ポチョム菌の全標準ステータス取得             | `GetStateAsync()`               |
| Status   |  POST  | `/external/status/values`               | 標準・拡張パラメータ値の一括取得             | `GetValuesAsync()`              |
| Status   |  POST  | `/external/status/update`               | 拡張パラメータ値の一括上書き更新             | `UpdateExternalValuesAsync()`   |
| Status   |  POST  | `/external/status/standard/definitions` | 標準パラメータ（定義・範囲）の取得           | `GetStandardDefinitionsAsync()` |
| Status   |  POST  | `/external/status/extended/definitions` | 拡張パラメータ（定義・範囲）の取得           | `GetExtendedDefinitionsAsync()` |
| Status   |  POST  | `/external/status/standard/add`         | 標準パラメータ（満腹度・スタミナ等）の加減算 | `AddStandardValuesAsync()`      |
| Status   |  POST  | `/external/status/extended/add`         | 拡張パラメータ（数値型）の加減算             | `AddExtendedValuesAsync()`      |
| Status   |  POST  | `/external/status/growth`               | マイセルリンク蓄積値・成長段階一覧の取得     | `GetGrowthAsync()`              |

### 5. お世話・アクション (Actions)
| Category | Method | Path                      | Description                          | 対応C#メソッド  |
| -------- | :----: | ------------------------- | ------------------------------------ | --------------- |
| Action   |  POST  | `/external/action/save`   | 現在の状態をディスクへ即時手動セーブ | `SaveAsync()`   |
| Action   |  POST  | `/external/action/eat`    | 食事アクションの開始・実行           | `EatAsync()`    |
| Action   |  POST  | `/external/action/sleep`  | 睡眠モードへの移行                   | `SleepAsync()`  |
| Action   |  POST  | `/external/action/wakeup` | 睡眠モードからの起床・復帰           | `WakeupAsync()` |
| Action   |  POST  | `/external/action/mood`   | 表情・ポーズ（気分）の明示的変更     | `MoodAsync()`   |

### 6. 画像・メディアアセット (Media)
| Category | Method | Path                               | Description                                   | 対応C#メソッド                   |
| -------- | :----: | ---------------------------------- | --------------------------------------------- | -------------------------------- |
| Media    |  GET   | `/external/image/sprite`           | キャラクターのドットスプライト画像（PNG）取得 | `GetSpriteImageBytesAsync()`     |
| Media    |  GET   | `/external/image/background`       | 現在の背景画像（PNG）取得                     | `GetBackgroundImageBytesAsync()` |
| Media    |  GET   | `/external/image/pose/{pose_name}` | 指定ポーズのキャラクター画像（PNG）取得       | `GetPoseImageBytesAsync()`       |

### 7. イベント・物語生成 (Events)
| Category | Method | Path                               | Description                                        | 対応C#メソッド               |
| -------- | :----: | ---------------------------------- | -------------------------------------------------- | ---------------------------- |
| Events   |  GET   | `/external/event/templates`        | 利用可能なイベントレイアウトテンプレートID一覧取得 | `GetEventTemplatesAsync()`   |
| Events   |  POST  | `/external/event/templates/upload` | カスタムテンプレートYAMLのアップロード             | `UploadEventTemplateAsync()` |
| Events   |  POST  | `/external/event/page`             | EPUB物語に挿入する新しいイベントページの生成       | `CreateEventPageAsync()`     |

### 8. 生成AI連携 (Generative AI)
| Category | Method | Path                          | Description                             | 対応C#メソッド        |
| -------- | :----: | ----------------------------- | --------------------------------------- | --------------------- |
| LLM      |  POST  | `/external/llm/jobs`          | 非同期LLMテキスト生成ジョブの発行       | `CreateLlmJobAsync()` |
| LLM      |  GET   | `/external/llm/jobs/{job_id}` | LLMジョブのステータス確認・生成結果取得 | `GetLlmJobAsync()`    |
| LLM      | DELETE | `/external/llm/jobs/{job_id}` | メモリ上のLLMジョブデータの削除・解放   | `DeleteLlmJobAsync()` |