# Godot基礎知識メモ

Godotでの開発に必要な基本概念と用語集

## Godotの基本構造

### シーン (Scene)
- Godotの基本単位
- ノードのツリー構造で構成される
- 再利用可能なコンポーネント
- `.tscn`ファイルで保存される

### ノード (Node)
- シーンを構成する要素
- 親子関係でツリー構造を形成
- 各ノードは特定の機能を持つ
- 例: Node2D, Sprite2D, RigidBody2Dなど

### ノードツリーの例
```
Main (Node2D)
├── Background (ColorRect)
├── Container (Node2D)
│   ├── WallLeft (StaticBody2D)
│   ├── WallRight (StaticBody2D)
│   └── WallBottom (StaticBody2D)
└── UI (CanvasLayer)
    └── ScoreLabel (Label)
```

---

## よく使うノードタイプ

### 基本ノード

#### `Node`
- 最も基本的なノード
- ロジック管理に使用

#### `Node2D`
- 2Dゲームの基本ノード
- 位置、回転、スケールを持つ
- Transform（座標変換）が使える

### 描画系

#### `Sprite2D`
- 画像を表示
- テクスチャを設定して使用

#### `ColorRect`
- 単色の矩形を描画
- プレースホルダーやUIに便利

### 物理演算系

#### `RigidBody2D`
- 物理演算が効くボディ
- 重力の影響を受ける
- 衝突検出が可能
- **用途**: フルーツなど動的オブジェクト

#### `StaticBody2D`
- 静的な（動かない）ボディ
- 他の物理ボディと衝突する
- **用途**: 壁、床など固定オブジェクト

#### `Area2D`
- トリガー（検出エリア）
- 物理演算なしで衝突検出
- **用途**: ゲームオーバーライン、センサー

#### `CollisionShape2D`
- 当たり判定の形状
- 物理ボディの子ノードとして配置
- **Shape**: RectangleShape2D, CircleShape2D, CapsuleShape2Dなど

### UI系

#### `CanvasLayer`
- UI要素を画面に固定表示
- カメラの影響を受けない

#### `Control`
- UI要素の基底クラス
- アンカーとマージンでレイアウト

#### `Label`
- テキストを表示
- スコアやタイトルに使用

#### `Button`
- クリック可能なボタン

---

## C#スクリプトの基本

### スクリプトのテンプレート

```csharp
using Godot;
using System;

public partial class MyNode : Node2D
{
    // メンバ変数
    private int score = 0;

    // ノードがシーンに追加された時（初期化）
    public override void _Ready()
    {
        GD.Print("ノードが準備できました");
    }

    // 毎フレーム呼ばれる
    public override void _Process(double delta)
    {
        // delta: 前フレームからの経過時間（秒）
    }

    // 物理演算の更新（固定間隔）
    public override void _PhysicsProcess(double delta)
    {
        // 物理演算のロジックはここ
    }

    // 入力処理
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseEvent)
        {
            if (mouseEvent.Pressed)
            {
                GD.Print("マウスクリック");
            }
        }
    }
}
```

### 重要なメソッド

- `_Ready()`: 初期化処理
- `_Process(double delta)`: 毎フレーム実行（描画更新）
- `_PhysicsProcess(double delta)`: 物理演算の更新（固定60FPS）
- `_Input(InputEvent @event)`: 入力イベント処理

---

## シグナル (Signal)

イベント駆動の仕組み

### シグナルの使い方

```csharp
// シグナルの定義
[Signal]
public delegate void ScoreChangedEventHandler(int newScore);

// シグナルの発火
EmitSignal(SignalName.ScoreChanged, score);

// シグナルの接続（他のノードで）
GetNode<MyNode>("MyNode").ScoreChanged += OnScoreChanged;

private void OnScoreChanged(int newScore)
{
    GD.Print($"スコアが変わりました: {newScore}");
}
```

### よく使う組み込みシグナル

- `body_entered(Node2D body)`: 物理ボディが衝突した
- `area_entered(Area2D area)`: エリアに入った
- `pressed()`: ボタンが押された
- `timeout()`: タイマーが終了した

---

## ノードの取得と操作

### ノードの取得

```csharp
// 名前で取得
var player = GetNode<Player>("Player");

// パスで取得
var label = GetNode<Label>("UI/ScoreLabel");

// 子ノードを取得
var children = GetChildren();

// 親ノードを取得
var parent = GetParent();
```

### ノードの追加・削除

```csharp
// シーンをロード
var fruitScene = GD.Load<PackedScene>("res://Fruit.tscn");

// インスタンス化
var fruit = fruitScene.Instantiate<Fruit>();

// シーンツリーに追加
AddChild(fruit);

// 位置を設定
fruit.Position = new Vector2(100, 100);

// ノードを削除（次のフレームで）
fruit.QueueFree();
```

---

## 座標系

### グローバル座標 vs ローカル座標

- **GlobalPosition**: ワールド上の絶対座標
- **Position**: 親ノードからの相対座標

```csharp
// ローカル座標を設定
node.Position = new Vector2(100, 50);

// グローバル座標を設定
node.GlobalPosition = new Vector2(360, 640);
```

---

## 物理演算の設定

### RigidBody2Dの主要プロパティ

- **Mass**: 質量（重さ）
- **Gravity Scale**: 重力の影響度（1.0がデフォルト）
- **Linear Damp**: 直線運動の減衰
- **Angular Damp**: 回転運動の減衰
- **Lock Rotation**: 回転を固定

### コリジョンレイヤーとマスク

- **Collision Layer**: このオブジェクトが属するレイヤー
- **Collision Mask**: このオブジェクトが衝突を検出するレイヤー

例:
- Layer 1: フルーツ
- Layer 2: 壁
- Layer 3: ゲームオーバーライン

---

## デバッグ

### コンソール出力

```csharp
// 通常の出力
GD.Print("メッセージ");

// 複数の値
GD.Print("x: ", x, " y: ", y);

// 警告
GD.PushWarning("警告メッセージ");

// エラー
GD.PushError("エラーメッセージ");
```

### デバッグ描画

Godotエディタの「デバッグ」→「可視化」で：
- 衝突形状の表示
- ナビゲーションの表示
- などが確認できる

---

## リソースパス

Godotでは`res://`がプロジェクトのルートディレクトリ

```csharp
// シーンをロード
var scene = GD.Load<PackedScene>("res://scenes/Fruit.tscn");

// テクスチャをロード
var texture = GD.Load<Texture2D>("res://sprites/fruit.png");
```

---

## プロジェクト設定

`project.godot`または「プロジェクト」→「プロジェクト設定」で設定

### 重要な設定項目

- **Display/Window/Size**: ウィンドウサイズ
- **Display/Window/Stretch/Mode**: 画面のスケーリング
- **Physics/2D/Default Gravity**: デフォルトの重力
- **Input Map**: キー入力の設定

---

## よく使うGodotのクラス

### Vector2
2D座標やベクトルを表す

```csharp
var pos = new Vector2(100, 200);
var direction = new Vector2(1, 0).Normalized();
var distance = pos.Length();
```

### Tween
アニメーション補間

```csharp
var tween = CreateTween();
tween.TweenProperty(node, "position", new Vector2(100, 100), 1.0);
```

### Timer
時間経過の処理

```csharp
var timer = new Timer();
AddChild(timer);
timer.WaitTime = 2.0;
timer.OneShot = true;
timer.Timeout += OnTimerTimeout;
timer.Start();
```

---

## 次に学ぶべきこと

プロジェクトを進めながら以下を学習：
- [ ] Tweenを使ったアニメーション
- [ ] Particleでエフェクト
- [ ] AudioStreamPlayerで効果音
- [ ] FileAccessでデータ保存
- [ ] Autoloadでシングルトン管理

---

## 参考リソース

- [Godot公式ドキュメント (日本語)](https://docs.godotengine.org/ja/stable/)
- [C# API リファレンス](https://docs.godotengine.org/en/stable/classes/index.html)
- [2D物理演算](https://docs.godotengine.org/ja/stable/tutorials/physics/physics_introduction.html)
