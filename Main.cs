using Godot;
using System;
using System.Linq;

public partial class Main : Node2D
{
	// ゲーム領域の定義
	private const int GameWidth = 720;
	private const int GameHeight = 1280;
	private const int ContainerWidth = 600;
	private const int ContainerHeight = 1000;
	private const int WallThickness = 20;

	// 容器の位置（画面中央）
	private Vector2 ContainerPosition => new Vector2(GameWidth / 2, GameHeight / 2 + 100);

	public override void _Ready()
	{
		GD.Print("スイカゲーム開始！");
		SetupBackground();
		SetupContainer();
		SetupGameOverLine();
	}

	// 背景の設定
	private void SetupBackground()
	{
		// 背景全体（明るい木目調の色）
		var background = new ColorRect
		{
			Color = new Color(0.95f, 0.88f, 0.75f), // 明るい木目ベージュ
			Size = new Vector2(GameWidth, GameHeight),
			Position = Vector2.Zero
		};
		AddChild(background);
		background.ZIndex = -10;

		// 上部エリア（少し濃い色）
		var topArea = new ColorRect
		{
			Color = new Color(0.92f, 0.85f, 0.70f),
			Size = new Vector2(GameWidth, 200),
			Position = Vector2.Zero
		};
		AddChild(topArea);
		topArea.ZIndex = -9;

		// ゲームエリアの背景（容器の後ろ）
		var gameAreaBg = new ColorRect
		{
			Color = new Color(0.98f, 0.96f, 0.92f), // ごく薄いベージュ
			Size = new Vector2(ContainerWidth, ContainerHeight),
			Position = new Vector2(
				ContainerPosition.X - ContainerWidth / 2,
				ContainerPosition.Y - ContainerHeight / 2
			)
		};
		AddChild(gameAreaBg);
		gameAreaBg.ZIndex = -8;
	}

	// 容器（壁）の設定
	private void SetupContainer()
	{
		var containerNode = new Node2D
		{
			Name = "Container",
			Position = ContainerPosition
		};
		AddChild(containerNode);

		// 左の壁
		CreateWall(containerNode, "WallLeft",
			new Vector2(-ContainerWidth / 2 - WallThickness / 2, 0),
			new Vector2(WallThickness, ContainerHeight));

		// 右の壁
		CreateWall(containerNode, "WallRight",
			new Vector2(ContainerWidth / 2 + WallThickness / 2, 0),
			new Vector2(WallThickness, ContainerHeight));

		// 下の壁
		CreateWall(containerNode, "WallBottom",
			new Vector2(0, ContainerHeight / 2 + WallThickness / 2),
			new Vector2(ContainerWidth + WallThickness * 2, WallThickness));
	}

	// 壁を作成するヘルパーメソッド
	private void CreateWall(Node2D parent, string name, Vector2 position, Vector2 size)
	{
		// StaticBody2D: 動かない物理オブジェクト
		var wall = new StaticBody2D
		{
			Name = name,
			Position = position
		};
		parent.AddChild(wall);

		// 衝突形状（矩形）
		var collision = new CollisionShape2D();
		var shape = new RectangleShape2D
		{
			Size = size
		};
		collision.Shape = shape;
		wall.AddChild(collision);

		// 見た目（木箱風の茶色）
		var visual = new ColorRect
		{
			Color = new Color(0.55f, 0.35f, 0.20f), // 木箱の茶色
			Size = size,
			Position = -size / 2
		};
		wall.AddChild(visual);

		// 木目風の影を追加（立体感）
		var shadow = new ColorRect
		{
			Color = new Color(0.35f, 0.22f, 0.12f, 0.5f), // 濃い茶色の影
			Size = new Vector2(size.X, 5),
			Position = new Vector2(-size.X / 2, size.Y / 2 - 5)
		};
		wall.AddChild(shadow);
	}

	// ゲームオーバーラインの設定
	private void SetupGameOverLine()
	{
		// Area2D: 衝突検出用（物理演算なし）
		var gameOverLine = new Area2D
		{
			Name = "GameOverLine",
			Position = new Vector2(
				ContainerPosition.X,
				ContainerPosition.Y - ContainerHeight / 2 + 150 // 容器の上部から少し下
			)
		};
		AddChild(gameOverLine);

		// 衝突形状
		var collision = new CollisionShape2D();
		var shape = new RectangleShape2D
		{
			Size = new Vector2(ContainerWidth, 10)
		};
		collision.Shape = shape;
		gameOverLine.AddChild(collision);

		// 視覚的な表示（赤い点線風）
		var visual = new ColorRect
		{
			Color = new Color(1.0f, 0.2f, 0.2f, 0.6f), // 半透明の赤
			Size = new Vector2(ContainerWidth, 3),
			Position = new Vector2(-ContainerWidth / 2, -1.5f)
		};
		gameOverLine.AddChild(visual);

		// ゲームオーバー検出（後のステップで使用）
		gameOverLine.BodyEntered += OnGameOverLineEntered;
	}

	// ゲームオーバーライン侵入時の処理（後で実装）
	private void OnGameOverLineEntered(Node2D body)
	{
		GD.Print($"ゲームオーバーライン接触: {body.Name}");
		// 将来的にここでゲームオーバー判定を行う
	}

	// 入力処理（テスト用：クリックでフルーツをドロップ）
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseEvent)
		{
			if (mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
			{
				// クリック位置にフルーツを生成
				SpawnFruit(mouseEvent.Position, FruitType.Cherry);
			}
		}
	}

	// フルーツを生成
	private void SpawnFruit(Vector2 position, FruitType type)
	{
		var fruit = new Fruit
		{
			Type = type,
			Position = position
		};

		AddChild(fruit);

		// 合体シグナルを接続
		fruit.MergeRequested += OnFruitMergeRequested;

		GD.Print($"{fruit.GetFruitName()}を生成: {position}");
	}

	// フルーツ合体リクエストの処理
	private void OnFruitMergeRequested(Fruit senderFruit, Fruit otherFruit, Vector2 position)
	{
		// 両方のフルーツが有効か確認
		if (!IsInstanceValid(senderFruit) || !IsInstanceValid(otherFruit)) return;
		if (senderFruit == otherFruit) return;

		// 既に合体処理中のフルーツかチェック
		if (senderFruit.IsInGroup("merging") || otherFruit.IsInGroup("merging")) return;

		// 合体処理中フラグを立てる
		senderFruit.AddToGroup("merging");
		otherFruit.AddToGroup("merging");

		// 両方のフルーツを削除
		senderFruit.QueueFree();
		otherFruit.QueueFree();

		// 新しいフルーツを生成（1サイズ大きい）
		FruitType nextType = Fruit.GetNextType(senderFruit.Type);
		SpawnFruit(position, nextType);
	}

	public override void _Process(double delta)
	{
	}
}
