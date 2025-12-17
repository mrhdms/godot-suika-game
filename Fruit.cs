using Godot;
using System;

// フルーツの種類を定義
public enum FruitType
{
	Cherry = 0,      // さくらんぼ
	Strawberry = 1,  // いちご
	Grape = 2,       // ぶどう
	Dekopon = 3,     // デコポン
	Persimmon = 4,   // 柿
	Apple = 5,       // りんご
	Pear = 6,        // 梨
	Peach = 7,       // 桃
	Pineapple = 8,   // パイナップル
	Melon = 9,       // メロン
	Watermelon = 10  // すいか（最大）
}

public partial class Fruit : RigidBody2D
{
	// フルーツの種類
	public FruitType Type { get; set; } = FruitType.Cherry;

	// 合体可能フラグ（ドロップ直後は合体しない）
	private bool canMerge = false;
	private Timer mergeTimer;

	// 各フルーツのサイズ（半径）
	private static readonly float[] FruitSizes = new float[]
	{
		25,   // Cherry
		35,   // Strawberry
		45,   // Grape
		55,   // Dekopon
		65,   // Persimmon
		75,   // Apple
		85,   // Pear
		95,   // Peach
		110,  // Pineapple
		130,  // Melon
		150   // Watermelon
	};

	// 各フルーツの色
	private static readonly Color[] FruitColors = new Color[]
	{
		new Color(0.9f, 0.1f, 0.2f),    // Cherry: 赤
		new Color(1.0f, 0.3f, 0.4f),    // Strawberry: ピンク
		new Color(0.6f, 0.3f, 0.7f),    // Grape: 紫
		new Color(1.0f, 0.6f, 0.2f),    // Dekopon: オレンジ
		new Color(1.0f, 0.5f, 0.0f),    // Persimmon: オレンジ
		new Color(0.9f, 0.2f, 0.2f),    // Apple: 赤
		new Color(0.9f, 0.9f, 0.5f),    // Pear: 黄緑
		new Color(1.0f, 0.7f, 0.7f),    // Peach: 桃色
		new Color(0.9f, 0.7f, 0.2f),    // Pineapple: 黄色
		new Color(0.7f, 0.9f, 0.5f),    // Melon: 緑
		new Color(0.2f, 0.7f, 0.3f)     // Watermelon: 濃い緑
	};

	// シグナル: 合体可能な衝突が発生
	[Signal]
	public delegate void MergeRequestedEventHandler(Fruit senderFruit, Fruit otherFruit, Vector2 position);

	public override void _Ready()
	{
		// 物理設定
		GravityScale = 1.0f;
		LinearDamp = 0.5f;  // 空気抵抗（少し減衰）
		AngularDamp = 2.0f; // 回転の減衰
		LockRotation = false; // 回転を許可

		// 衝突検出を有効化（重要！）
		ContactMonitor = true;
		MaxContactsReported = 10;

		// フルーツの見た目と当たり判定を作成
		SetupFruit();

		// 衝突検出
		BodyEntered += OnBodyEntered;

		// 合体タイマー（ドロップ直後の無敵時間）
		mergeTimer = new Timer
		{
			WaitTime = 0.3,
			OneShot = true
		};
		AddChild(mergeTimer);
		mergeTimer.Timeout += () => canMerge = true;
		mergeTimer.Start();
	}

	// フルーツのセットアップ
	private void SetupFruit()
	{
		float radius = GetRadius();

		// 衝突形状（円形）
		var collision = new CollisionShape2D();
		var shape = new CircleShape2D
		{
			Radius = radius
		};
		collision.Shape = shape;
		AddChild(collision);

		// 見た目（円形の色）
		var visual = new Sprite2D();
		var image = Image.CreateEmpty((int)(radius * 2), (int)(radius * 2), false, Image.Format.Rgba8);

		// 円を描画
		for (int y = 0; y < image.GetHeight(); y++)
		{
			for (int x = 0; x < image.GetWidth(); x++)
			{
				float dx = x - radius;
				float dy = y - radius;
				float distance = Mathf.Sqrt(dx * dx + dy * dy);

				if (distance <= radius)
				{
					// 中心に向かって少し明るくするグラデーション
					float brightness = 1.0f - (distance / radius) * 0.3f;
					Color baseColor = GetColor();
					image.SetPixel(x, y, new Color(
						baseColor.R * brightness,
						baseColor.G * brightness,
						baseColor.B * brightness,
						1.0f
					));
				}
			}
		}

		visual.Texture = ImageTexture.CreateFromImage(image);
		visual.Centered = true;
		AddChild(visual);

		// デバッグ用のラベル
		var label = new Label
		{
			Text = GetFruitName(),
			Position = new Vector2(-radius / 2, -radius / 2),
			Modulate = new Color(1, 1, 1, 0.8f)
		};
		label.AddThemeColorOverride("font_color", Colors.White);
		label.AddThemeColorOverride("font_outline_color", Colors.Black);
		label.AddThemeConstantOverride("outline_size", 2);
		AddChild(label);
	}

	// 衝突時の処理
	private void OnBodyEntered(Node body)
	{
		if (!canMerge) return;

		if (body is Fruit otherFruit)
		{
			// 同じ種類で、すいか以外なら合体可能
			if (Type == otherFruit.Type && Type != FruitType.Watermelon)
			{
				// 合体リクエストを発行（自分と相手を両方渡す）
				Vector2 mergePosition = (GlobalPosition + otherFruit.GlobalPosition) / 2;
				EmitSignal("MergeRequested", this, otherFruit, mergePosition);
			}
		}
	}

	// フルーツの半径を取得
	public float GetRadius()
	{
		return FruitSizes[(int)Type];
	}

	// フルーツの色を取得
	public Color GetColor()
	{
		return FruitColors[(int)Type];
	}

	// フルーツの名前を取得
	public string GetFruitName()
	{
		return Type switch
		{
			FruitType.Cherry => "さくらんぼ",
			FruitType.Strawberry => "いちご",
			FruitType.Grape => "ぶどう",
			FruitType.Dekopon => "デコポン",
			FruitType.Persimmon => "柿",
			FruitType.Apple => "りんご",
			FruitType.Pear => "梨",
			FruitType.Peach => "桃",
			FruitType.Pineapple => "パイナップル",
			FruitType.Melon => "メロン",
			FruitType.Watermelon => "すいか",
			_ => "不明"
		};
	}

	// 次のサイズのフルーツを取得
	public static FruitType GetNextType(FruitType current)
	{
		if (current == FruitType.Watermelon)
			return FruitType.Watermelon; // すいかは最大

		return (FruitType)((int)current + 1);
	}
}
