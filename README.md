# GoghUnlimitedText

> 讓 gogh 的文字輸入自由到底。
> 聊天、個人資料、任務內容，想打多少就打多少。

[![Latest Release](https://img.shields.io/github/v/release/TheFool77777/GoghUnlimitedText?display_name=tag&style=flat-square)](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/TheFool77777/GoghUnlimitedText/total?style=flat-square)](https://github.com/TheFool77777/GoghUnlimitedText/releases)
[![License](https://img.shields.io/badge/license-MIT-6f42c1?style=flat-square)](LICENSE)

**[立即下載 ZIP](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.zip)　·　[查看完整下載頁](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest)**

![GoghUnlimitedText 使用畫面](docs/cover.png)

上圖就是這個模組的效果：文字欄位不再被原本的字數限制卡住。

實際遊戲畫面：

![遊戲中的文字輸入欄位](docs/demo.png)

[繁體中文](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md) · [日本語](README.ja.md)

## 這是什麼？

GoghUnlimitedText 是一個讓 gogh 可以自由輸入長文字的小模組。

安裝很簡單：裝好 MelonLoader，把 `GoghUnlimitedText.dll` 丟進 `Mods`，再開啟遊戲。

## 安裝方式

### 第 1 步：安裝 MelonLoader

1. 開啟 [MelonLoader Installer 官方下載頁](https://github.com/LavaGang/MelonLoader.Installer/releases)。
2. 下載安裝器並開啟。
3. 在安裝器裡選擇 gogh 的 `gogh.exe`。
4. 版本選 **MelonLoader 0.7.3**，按下 **Install**。

### 第 2 步：啟動一次遊戲

從 Steam 開啟 gogh，看到遊戲主畫面後關閉遊戲。

這一步會自動建立 `Mods` 資料夾。

### 第 3 步：放入 DLL

1. 到 [GoghUnlimitedText Releases](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest) 下載 `GoghUnlimitedText.zip`。
2. 解壓縮 ZIP。
3. 把裡面的 `GoghUnlimitedText.dll` 放進 gogh 資料夾的 `Mods`。
4. 再次開啟遊戲，完成。

遊戲資料夾通常可以從 Steam 找到：

**收藏庫 → 右鍵 gogh → 管理 → 瀏覽本機檔案**

放好之後，檔案位置會是：

```text
gogh 資料夾\Mods\GoghUnlimitedText.dll
```

## 下載

- [下載最新 ZIP](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.zip)
- [下載 DLL](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.dll)
- [MelonLoader Installer 官方下載](https://github.com/LavaGang/MelonLoader.Installer/releases)

## 確認成功

開啟遊戲後，在聊天、個人資料或任務欄位輸入一長串文字。只要不再被字數上限截斷，就代表成功。

也可以在 `MelonLoader\Logs` 裡搜尋：

```text
GoghUnlimitedText 0.2.0 loaded.
```

## 常見問題

### 找不到 Mods 資料夾

先用 MelonLoader 開啟一次遊戲，看到主畫面後關閉，`Mods` 就會出現。

### 安裝後沒有作用

確認 `GoghUnlimitedText.dll` 放在：

```text
Mods\GoghUnlimitedText.dll
```

然後重新開啟遊戲。

### 文字很多，但欄位看起來沒有變大

模組會解除輸入長度限制，遊戲原本的欄位外觀則維持不變。你仍然可以輸入完整內容。

## 移除

關閉遊戲，刪除這個檔案即可：

```text
Mods\GoghUnlimitedText.dll
```

## 其他模組

其他 gogh 模組，安裝方式都一樣，把 DLL 放進同一個 `Mods` 資料夾就能一起使用：

| 模組 | 內容 | 下載 |
|---|---|---|
| [GoghShaders](https://github.com/TheFool77777/GoghShaders) | 更漂亮的天空、海和燈光，還多了下雪和煙火兩種天氣 | [ZIP](https://github.com/TheFool77777/GoghShaders/releases/latest/download/GoghShaders.zip) |
| [GoghOptimizer](https://github.com/TheFool77777/GoghOptimizer) | 讓遊戲更順、更省資源，幀數更高、進房間更快，還修了幾個官方小問題 | [ZIP](https://github.com/TheFool77777/GoghOptimizer/releases/latest/download/GoghOptimizer.zip) |
| [freecam](https://github.com/TheFool77777/freecam) | 突破房間的鏡頭邊界，單人房與多人房都能自由拉遠、移動視角 | [ZIP](https://github.com/TheFool77777/freecam/releases/latest/download/freecam.zip) |
| [GoghPetChat](https://github.com/TheFool77777/GoghPetChat) | 桌寵模式頭上顯示自己和室友的任務，點一下就能直接修改 | [ZIP](https://github.com/TheFool77777/GoghPetChat/releases/latest/download/GoghPetChat.zip) |

## 作者

**TheFool77777**

## 授權

[MIT License](LICENSE)
