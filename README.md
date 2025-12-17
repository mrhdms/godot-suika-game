# スイカゲーム (Godot学習プロジェクト)

Godot Engine 4.5 + C#を使った簡易スイカゲームの実装プロジェクト

## プロジェクト概要

このプロジェクトは、Godotを初めて学習しながら、段階的にスイカゲーム（落ち物パズルゲーム）を作成することを目的としています。

## 技術スタック

- **エンジン**: Godot 4.5
- **言語**: C# (.NET 8.0)
- **レンダラー**: GL Compatibility

## プロジェクト構造

```
suika/
├── README.md                 # このファイル
├── docs/                     # ドキュメント類
│   ├── LEARNING_STEPS.md    # 学習ステップ詳細
│   └── GODOT_BASICS.md      # Godot基礎知識メモ
├── project.godot            # Godotプロジェクト設定
├── Main.cs                  # メインスクリプト
├── main.tscn                # メインシーン
└── (今後追加される各種リソース)
```

## 現在の状態

- [x] プロジェクト初期設定完了
- [x] メインシーン・スクリプト作成
- [ ] ゲーム基盤実装
- [ ] フルーツシステム実装
- [ ] 物理演算・合体システム実装

## 開発の進め方

1. [docs/LEARNING_STEPS.md](docs/LEARNING_STEPS.md)で各ステップの詳細を確認
2. 一つずつステップを実装
3. 動作確認しながら進める
4. 学んだことを記録

## 参考リンク

- [Godot公式ドキュメント](https://docs.godotengine.org/)
- [Godot C# API](https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/)
