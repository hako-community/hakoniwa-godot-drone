# hakoniwa-godot-drone

Godot 4 上で動作するオープンソースの**箱庭ドローンシミュレータ基盤（Godot / C# エディション）**です。

箱庭（Hakoniwa）シミュレーションフレームワークと連携し、ドローンの物理演算・モーター推力制御・各種センサー（LiDAR, Radar, カメラ）のリアルタイム可視化およびインタラクティブな操縦環境を提供します。

---

## 主な機能と収録シーン

| シーン | パス | 主な内容・機能 |
| :--- | :--- | :--- |
| **基本ドローン** | `Scenes/drone_1.tscn` | ・標準機体 `Origin-01` による飛行シミュレーション<br>・バッテリー残量・電圧、姿勢（ロール/ピッチ）、方位マップHUD<br>・インプロセス・スタンドアロン実行対応 |
| **センサー可視化** | `Scenes/sensor_viz.tscn` | ・LiDAR 点群（PointCloud）および Radar 探知範囲のリアルタイム 3D 描画<br>・障害物・環境メッシュとの干渉可視化 |
| **複数機体回避** | `Scenes/two_drone_avoid.tscn` | ・2機のドローン（自機・僚機）による近接検知・衝突回避シミュレーション |
| **AI猫インタラクション** | `Scenes/drone_cat_1.tscn` | ・ドローンを追跡・跳躍攻撃する AI 猫（Cat モジュール）とのインタラクティブ飛行 |
| **8 発機（drone3）** | `Scenes/drone3_hako.tscn`<br>`Scenes/drone3_viz.tscn` | ・**ロータ 8 発**の大型物流ドローン `drone3` の可視化（`DronePropeller` の N 発対応の実例）<br>・`drone3_hako`: 箱庭 PDU（`Drone/pos`・`Drone/motor`）で外部の物理シミュレータから駆動<br>・`drone3_viz`: 箱庭なしでデモ駆動・ch とロータの対応づけの自動検証（`-- --selftest`） |
| **6 発ヘキサ（logi_hex6）** | `Scenes/logi_hex6_hako.tscn`<br>`Scenes/logi_hex6_viz.tscn` | ・物流向け 6 発ヘキサ（円弧ガード・荷物箱・風況センサつきのデモ構成）<br>・`_hako`: 箱庭のプラントから駆動／`_viz`: 箱庭なしの表示と `-- --selftest` |
| **空撮クアッド（shell_quad35）** | `Scenes/shell_quad35_hako.tscn`<br>`Scenes/shell_quad35_viz.tscn` | ・軸距 350 mm の一体シェル機。カメラを上下に傾けられる（`GimbalPitch.cs`・見た目だけ）<br>・`_hako`: 箱庭のプラントから駆動／`_viz`: 箱庭なしの表示と `-- --selftest`・`-- --gimbal-test` |

---

## 搭載機体モデル: `Origin-01` / `drone3`

本リポジトリでは、完全オープンソースでモジュール化された標準ドローンモデル **`Origin-01`**（`Models/origin-01/`）を採用しています。

- **モジュール構造**:
  - `origin_01_body.tscn`: メインフレーム・キャノピー
  - `propeller.tscn`: 高速回転アニメーション対応の黒色プロペラ
  - `origin_01_camera.glb` / `origin_01_lidar.glb` / `origin_01_transporter.glb`: 各種拡張センサー・アタッチメント
- **物理・スケール**:
  - 実寸大スケール（1:1）および `parts_param.json` に基づく物理プロパティ定義

`Models/drone3/` には、共同研究で扱っている**ロータ 8 発の大型物流ドローン `drone3`**（差し渡し約 3.4 m）も
収録しています。**ロータが 4 発でない機体**を扱う際の実例として利用できます
（`DronePropeller` の N 発対応・回転方向の個別指定・ch とロータの対応づけの自動検証）。
詳細は `Models/drone3/README.md`。

`Models/logi_hex6/`（物流向け 6 発ヘキサ）と `Models/shell_quad35/`（軸距 350 mm の空撮クアッド）は、
image2sim-framework の設定 YAML から生成した GLB です。形を変えるときは YAML を直して作り直し、
同リポジトリの `scripts/drone_model/deploy_to_godot.py` で配置します（GLB を直接編集しないでください）。
箱庭で飛ばすときは、hakoniwa-mujoco-drone で次を実行します（Windows では Git Bash で、先に
`source tools/local_sdk/env_windows.bash`）。

```bash
VEH=logi_hex6    RADIUS=15 GODOT_ARGS="--resolution 1280x720" tools/planet_godot.bash earth
VEH=shell_quad35 RADIUS=15 GODOT_ARGS="--resolution 1280x720" tools/planet_godot.bash earth
```

---

## ディレクトリ構成

```tree
hakoniwa-godot-drone/
├── Cat/                     # AI猫モジュール（追跡ロジック、3Dモデル、テストシーン）
├── Materials/               # シェーダー、LEDマテリアル、テクスチャ
├── Models/                  # 機体・アタッチメントモデル (origin-01)
├── Plugins/                 # 各OS向け箱庭ネイティブ通信ライブラリ (DLL / SO / DYLIB)
│   ├── Android/ARM64
│   ├── Linux/x86_64
│   ├── Windows/x86_64
│   └── macOS/ARM64
├── Scenes/                  # メイン実行シーン群
├── Scripts/                 # C# および GDScript スクリプト
│   ├── Drone/               # 物理衝突・プロペラ・サウンド制御
│   ├── Components/          # センサー（LiDAR/Radar）、LED、UI
│   ├── hakoniwa-pdu/        # 箱庭 PDU メッセージ定義・シリアライザ
│   └── hakoniwa-sim/        # 箱庭アセット基盤 (HakoAsset)
├── config/                  # コントローラー・機体設定パラメータ
├── ros_types/               # ROS 2 / 箱庭 PDU 型定義・オフセット
├── project.godot            # Godot プロジェクト設定
└── hakoniwa_1.csproj        # .NET / C# プロジェクト定義
```

---

## 動作環境 & 必要要件

- **Godot Engine**: `Godot 4.7-stable_mono` (C# / .NET 対応版)
- **.NET SDK**: `.NET 8.0` または `.NET 9.0`
- **サポートOS**:
  - Windows 10 / 11 (64-bit)
  - macOS (Apple Silicon / Intel)
  - Linux (Ubuntu 22.04+ 等, x86_64)
  - Android (ARM64)

---

## 使い方

### 1. プロジェクトの起動

1. 本リポジトリをクローンします：
   ```bash
   git clone https://github.com/hako-community/hakoniwa-godot-drone.git
   ```
2. Godot Engine (Mono版) を起動し、本フォルダの `project.godot` を読み込みます。
3. `Scenes/drone_1.tscn` などを開いて「プロジェクトを実行（F5）」または「現在のシーンを実行（F6）」します。

### 1.1 箱庭が居るとき・居ないとき（2026-10-18〜）

| 場面 | 箱庭（プラント）が居る | 居ない |
| :--- | :--- | :--- |
| `drone_1`・`drone_cat_1`・`sensor_viz` | 箱庭経由で動く（PDU を写す） | **ローカル**で動く（内蔵 FC の `hakodrone.dll`・機体は `courses_drone`）。ゲームパッドかキーボードで操縦（アームはスティックの倒し込み、キーボードは Space） |
| そのほか（`drone3_hako`・`planet_*`・`deltaquad_hako`・`vtol_quadplane_hako`・`logi_hex6_hako`・`shell_quad35_hako`・`two_drone_avoid`） | 箱庭経由で動く | プラントが立つのを待ち、立ったら自動で繋がる |

* どちらで動くかは、場面の `DroneAvatar` の `enableOfflineMode` で決まります（hakodrone で配っている機体に合う、Origin-01 1 機の場面だけ有効）。
* 箱庭が居るかは、共有メモリの `mmap-0xff.bin`（`HAKO_CONFIG_PATH` の `core_mmap_path`）と、そこに書かれたマスタの PID が動いているかで判断します。
  箱庭が居ないまま箱庭コア（shakoc）を呼ぶと落ちるため、呼ぶ前に確かめています。プラントを強制終了して共有メモリが残っていても、ローカルで動きます。
* ローカルのときの物理は `courses_drone`（約 0.68 kg・ローター ±0.25 m の小型機。courses と同じ手ごたえ）です。見た目は Origin-01 の実寸（ローター ±0.84 m）なので、大きさ・重さの感じは見た目と一致しません。

### 1.2 内蔵 FC（hakodrone.dll）の取得（Windows）

`hakodrone.dll`・`mujoco.dll`（＋条文・ヘッダ・`manifest.json`）と機体の物理の定義（`SimModels/courses_drone`）は git に入れていません。
`native.lock.json` に書いた版を、ビルドのとき（Godot でのビルド・`dotnet build`）に `tools/fetch_native.ps1` が
非公開の [hako-community/releases-channel](https://github.com/hako-community/releases-channel) から取ってきて置きます。

* 初回だけ: `winget install GitHub.cli` → `gh auth login`（releases-channel を読む権限が要ります）
* 一度取れば、次からはネットワーク無しでもそのまま建ちます（版が同じなら取り直さない）
* 取らずに建てるとき（認証の無い CI など）: 環境変数 `HAKO_SKIP_FETCH_NATIVE=1`（箱庭経由だけで使えます）
* 開発中の hakodrone.dll を試すときは、環境変数 `HAKO_NATIVE_LIB_DIR` に hakodrone.dll のあるフォルダを指定します

### 1.3 内蔵 FC（libhakodrone.so）の取得と起動（Linux・2026-11-14〜）

Linux では `native.lock.json` の `"os": "linux"` の項目（`hakodrone-linux-x86_64.zip`）を、ビルドのとき（`dotnet build`）に
`tools/fetch_native.sh` が同じ releases-channel から取ってきて `Plugins/Linux/x86_64/` に置きます（`libhakodrone.so` と `libmujoco.so.3.9.0` は組で置く）。

```bash
sudo apt install gh && gh auth login            # 初回だけ（releases-channel を読む権限）
export DOTNET_ROOT=$HOME/.dotnet                # Godot mono が .NET 8 を探す場所（無いと起動時に落ちる）
dotnet build hakoniwa_1.csproj                  # → tools/fetch_native.sh
$GODOT_BIN --path . res://Scenes/drone_1.tscn   # 箱庭が居なければローカル（内蔵 FC）で動く
```

* 箱庭（プラント）と繋ぐときは、hakoniwa-mujoco-drone の `tools/local_sdk/env_linux.bash` を読んだシェルから起動します
  （`HAKO_NATIVE_LIB_DIR` がローカル SDK の `libshakoc.so` を指す。同梱の `Plugins/Linux/x86_64/libshakoc.so` もローカル SDK と同じ箱庭コア）。
* 全体を 1 本で建てるときは hakoniwa-mujoco-runtime の `tools/linux/setup_workspace.sh --drone --godot`（`docs/START_HERE_linux.md`）。

### 2. 箱庭外部制御 / シミュレーション連携

箱庭コンダクタや外部コントローラ（PX4 / ROS 2 / Python API 等）と通信連携して実行する場合は、箱庭の標準ワークフローに従ってコンダクタを起動後に Godot 側の「START」ボタンを押下してシミュレーションを開始します。

---

## ライセンス

本ソフトウェアは **[PolyForm Noncommercial License 1.0.0](LICENSE)** の下で公開されています。

- **非商用目的（研究、教育、個人での評価・学習など）**: 自由にご利用、改変、再配布が可能です。
- **商用利用（有償サービス、企業研修、商業プロダクトへの組み込み等）**: 商用ライセンスの取得が必要です。商用利用をご希望の際は、箱庭コミュニティ（Hakoniwa Community）までお問い合わせください。

Copyright (c) 2026 Hakoniwa Community.
