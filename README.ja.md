# GoghUnlimitedText

> gogh で文字を自由に入力。
> チャット、プロフィール、タスクの文字数制限を気にせず入力できます。

[![Latest Release](https://img.shields.io/github/v/release/TheFool77777/GoghUnlimitedText?display_name=tag&style=flat-square)](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/TheFool77777/GoghUnlimitedText/total?style=flat-square)](https://github.com/TheFool77777/GoghUnlimitedText/releases)
[![License](https://img.shields.io/badge/license-MIT-6f42c1?style=flat-square)](LICENSE)

**[ZIPをダウンロード](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.zip)　·　[すべてのリリースを見る](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest)**

![GoghUnlimitedText の使用画面](docs/cover.png)

このように、ゲーム本来の文字数制限で入力が途中で止まらなくなります。

実際のゲーム画面：

![ゲーム内の文字入力欄](docs/demo.png)

[繁體中文](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md) · [日本語](README.ja.md)

## これは何？

GoghUnlimitedText は **gogh: Focus with Your Avatar** 用の文字入力 mod です。

MelonLoader をインストールし、`GoghUnlimitedText.dll` を `Mods` に入れてゲームを起動するだけで使えます。

## インストール方法

### Step 1：MelonLoader をインストール

1. [MelonLoader 公式インストーラーのダウンロードページ](https://github.com/LavaGang/MelonLoader.Installer/releases)を開きます。
2. インストーラーをダウンロードして起動します。
3. gogh の `gogh.exe` を選択します。
4. **MelonLoader 0.7.3** を選び、**Install** をクリックします。

### Step 2：ゲームを一度起動

Steam から gogh を起動し、ゲームのメイン画面が表示されたら終了します。

これで `Mods` フォルダーが自動的に作成されます。

### Step 3：DLL を入れる

1. [GoghUnlimitedText Releases](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest) から `GoghUnlimitedText.zip` をダウンロードします。
2. ZIP を解凍します。
3. 中にある `GoghUnlimitedText.dll` を gogh の `Mods` フォルダーに入れます。
4. もう一度ゲームを起動すれば完了です。

ゲームフォルダーは Steam から開けます：

**ライブラリ → gogh を右クリック → 管理 → ローカルファイルを閲覧**

ファイルの場所は次のようになります：

```text
gogh フォルダー\Mods\GoghUnlimitedText.dll
```

## ダウンロード

- [最新 ZIP をダウンロード](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.zip)
- [DLL をダウンロード](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.dll)
- [MelonLoader インストーラー](https://github.com/LavaGang/MelonLoader.Installer/releases)

## 動作確認

ゲームを起動し、チャット、プロフィール、タスクの入力欄に長い文章を入力してください。途中で切れなければ成功です。

`MelonLoader\Logs` を開き、次の行を検索しても確認できます：

```text
GoghUnlimitedText 0.2.0 loaded.
```

## よくある質問

### Mods フォルダーが見つかりません

MelonLoader を入れた状態でゲームを一度起動し、メイン画面まで進んで終了してください。自動的に作成されます。

### インストールしたのに動きません

次の場所に DLL があるか確認してください：

```text
Mods\GoghUnlimitedText.dll
```

確認後、ゲームをもう一度起動してください。

### 入力欄の大きさが変わりません

この mod は入力できる文字数を増やします。ゲーム本来の入力欄の大きさはそのままですが、文章全体を入力できます。

## アンインストール

ゲームを終了して、次のファイルを削除してください：

```text
Mods\GoghUnlimitedText.dll
```

## ほかの Mod

ほかの gogh 向け Mod です。導入方法はどれも同じで、同じ `Mods` フォルダに DLL を入れれば一緒に使えます：

| Mod | 内容 | ダウンロード |
|---|---|---|
| [GoghShaders](https://github.com/TheFool77777/GoghShaders) | 空・海・ライティングをきれいにし、雪と花火の 2 つの天気を追加します | [ZIP](https://github.com/TheFool77777/GoghShaders/releases/latest/download/GoghShaders.zip) |
| [GoghOptimizer](https://github.com/TheFool77777/GoghOptimizer) | ゲームを軽く、なめらかに。フレームレートアップ、読み込み高速化、公式の小さな不具合も修正します | [ZIP](https://github.com/TheFool77777/GoghOptimizer/releases/latest/download/GoghOptimizer.zip) |
| [freecam](https://github.com/TheFool77777/freecam) | ルームのカメラ範囲の制限をなくし、ソロでもマルチでも自由に引いたり動かしたりできます | [ZIP](https://github.com/TheFool77777/freecam/releases/latest/download/freecam.zip) |
| [GoghPetChat](https://github.com/TheFool77777/GoghPetChat) | デスクトップマスコットで自分とルームメイトのミッションを頭の上に表示、クリックで編集できます | [ZIP](https://github.com/TheFool77777/GoghPetChat/releases/latest/download/GoghPetChat.zip) |

## 作者

**TheFool77777**

## ライセンス

[MIT License](LICENSE)
