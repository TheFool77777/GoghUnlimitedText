# GoghUnlimitedText

**gogh: Focus with Your Avatar** のチャット、プロフィール、ミッションの入力欄にある文字数制限を解除する非公式 MelonLoader mod です。

gogh、MelonLoader、Unity、ゲーム本体のファイルは含まれていません。

[繁體中文](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md) · [日本語](README.ja.md)

## 機能

- TMP / uGUI の `characterLimit` を解除します。
- チャット入力欄が初期化されるときに再設定される制限を解除します。
- ミッション入力欄の長さチェックと自動短縮を無効にします。
- 2 秒ごとに新しいシーンの入力欄を確認します。

これはクライアント側の入力制限だけを解除します。サーバーが長すぎるメッセージを拒否する場合があり、文字が画面の表示範囲を超えることもあります。

## ダウンロード

[Releases](https://github.com/TheFool77777/GoghUnlimitedText/releases) から最新の `GoghUnlimitedText.zip` をダウンロードしてください。

通常のインストールに必要なのは ZIP 内の `GoghUnlimitedText.dll` だけです。`Source code` の ZIP はインストールに使用しないでください。また、DLL を `Plugins` に入れないでください。

## インストール（Windows / Steam）

### 1. gogh のフォルダーを開く

Steam ライブラリで **gogh: Focus with Your Avatar** を右クリックし、「管理」→「ローカルファイルを閲覧」を選びます。`gogh.exe` があるフォルダーがゲームフォルダーです。

### 2. MelonLoader をインストールする

初心者には公式インストーラーがおすすめです。

1. [MelonLoader Installer Releases](https://github.com/LavaGang/MelonLoader.Installer/releases) から公式インストーラーをダウンロードします。
2. gogh を完全に終了します。
3. インストーラーを起動し、`gogh.exe` を選択します。
4. MelonLoader `0.7.3` を選び、「Install」を押します。
5. 完了したらインストーラーを閉じます。

公式ページ：[MelonLoader Installer](https://github.com/LavaGang/MelonLoader.Installer/releases) / [MelonLoader Releases](https://github.com/LavaGang/MelonLoader/releases)

インストーラーが使えない場合は `v0.7.3` のアーカイブをダウンロードし、中の `MelonLoader` フォルダー、`version.dll`、`dobby.dll` を `gogh.exe` と同じ場所に展開します。

### 3. gogh を一度起動する

Steam から gogh を起動し、メインメニューが表示されるまで待ちます。10 秒ほど待ってから通常どおり終了してください。初回起動が遅いのは正常です。MelonLoader が `Mods`、`UserData`、ログ、IL2CPP 関連フォルダーを作成します。

### 4. mod を入れる

ゲームフォルダー内の `Mods` を開き、Release ZIP から `GoghUnlimitedText.dll` をコピーします。

```text
gogh.exe
Mods\GoghUnlimitedText.dll
MelonLoader\
UserData\
```

`Plugins`、`UserLibs`、`gogh_Data` には入れないでください。

### 5. 読み込みを確認する

もう一度 gogh を起動し、`MelonLoader\Logs\` の最新ログを開きます。次の行を検索してください。

```text
GoghUnlimitedText 0.1.0 loaded.
```

この行があれば読み込み成功です。

## 設定

設定ファイルは通常 `UserData\MelonPreferences.cfg` です。

```toml
[GoghUnlimitedText]
Enabled = true
VerboseLog = false
```

`Enabled = false` で無効化できます。`VerboseLog = true` はトラブル調査のときだけ使用してください。

## 削除とトラブルシューティング

ゲームを終了して `Mods\GoghUnlimitedText.dll` を削除すれば mod を削除できます。MelonLoader まで削除する必要はありません。

動作しない場合は DLL が `Mods` にあるか、MelonLoader を一度起動したか、最新ログに `GoghUnlimitedText` があるかを確認してください。クラッシュした場合はまず DLL を削除し、パスワードや個人情報を含めずにログを Issue へ添付してください。

ゲームのアップデートで内部クラス名が変わると、mod の更新が必要になることがあります。動作確認済みは gogh `3.2.3` と MelonLoader `0.7.3` です。

## ソースからビルドする

Windows、.NET 8 SDK、MelonLoader を導入した gogh、そして gogh の初回起動が必要です。`Gogh.props.example` を `Gogh.props` にコピーしてゲームフォルダーを設定し、次を実行します。

```powershell
dotnet build GoghUnlimitedText.csproj -c Release
```

DLL は `bin\Release\GoghUnlimitedText.dll` に生成されます。

## ライセンス

MIT License。詳しくは [LICENSE](LICENSE) を確認してください。MelonLoader は必ず公式プロジェクトからダウンロードしてください。
