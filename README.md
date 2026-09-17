# GoghUnlimitedText

讓 **gogh: Focus with Your Avatar** 的聊天、個人資料與任務文字欄位不再被遊戲的字數上限擋住。

這是一個非官方的 MelonLoader mod，不是 gogh 官方功能，也不包含遊戲檔案。

[繁體中文](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md) · [日本語](README.ja.md)

## 功能

- 移除 TMP / uGUI 文字輸入欄位的 `characterLimit`。
- 解除聊天欄位重新套用的長度限制。
- 解除任務欄位的超長判定與自動縮短。
- 每 2 秒掃描新載入的畫面，處理之後才出現的輸入欄位。

這是「客戶端輸入限制解除」。遊戲伺服器仍可能拒絕過長的訊息；文字太長時也可能超出畫面可見範圍。

## 下載

請到 [Releases](https://github.com/TheFool77777/GoghUnlimitedText/releases) 下載最新的 `GoghUnlimitedText.zip`。

一般使用者只需要 ZIP 裡的 `GoghUnlimitedText.dll`。不要下載 `Source code` 來安裝，也不要把 DLL 放進 `Plugins`。

## 安裝教學（Windows / Steam）

### 第 1 步：找到 gogh 資料夾

1. 開啟 Steam。
2. 到「收藏庫」，找到 **gogh: Focus with Your Avatar**。
3. 右鍵遊戲 →「管理」→「瀏覽本機檔案」。
4. 你看到的資料夾裡應該有 `gogh.exe`。這就是之後要使用的遊戲資料夾。

### 第 2 步：安裝 MelonLoader

最簡單的方法是使用官方安裝器：

1. 從 [MelonLoader Installer Releases](https://github.com/LavaGang/MelonLoader.Installer/releases) 下載最新安裝器。
2. 關閉 gogh，確認 Steam 也沒有正在啟動遊戲。
3. 執行安裝器；如果 Windows SmartScreen 出現提示，確認檔案來自上述官方 GitHub 後按「仍要執行」。
4. 在安裝器中選擇 `gogh.exe`。
5. 選擇 MelonLoader `0.7.3`，按下 Install。
6. 安裝完成後關閉安裝器。

官方下載位置只有這兩個：

- [官方 MelonLoader Installer](https://github.com/LavaGang/MelonLoader.Installer/releases)
- [官方 MelonLoader Releases](https://github.com/LavaGang/MelonLoader/releases)

如果安裝器不能用，也可以從 `v0.7.3` Release 下載 ZIP，將 ZIP 裡的 `MelonLoader` 資料夾、`version.dll` 與 `dobby.dll` 解壓到和 `gogh.exe` 同一層。一般使用者建議優先使用安裝器。

### 第 3 步：第一次啟動遊戲

1. 從 Steam 啟動 gogh。
2. 等到看到遊戲主畫面。
3. 等 10 秒後正常關閉遊戲。

這一步會讓 MelonLoader 產生 `Mods`、`UserData`、`MelonLoader/Logs` 和 IL2CPP 相關檔案。第一次啟動比較久是正常的。

### 第 4 步：安裝 GoghUnlimitedText

1. 回到剛才找到的 gogh 資料夾。
2. 打開 `Mods` 資料夾；完整路徑會像這樣：

   ```text
   ...\gogh Focus with Your Avatar\Mods\
   ```

3. 從本專案 Release ZIP 解壓出 `GoghUnlimitedText.dll`。
4. 把 **只有這個 DLL** 複製到 `Mods`。

最後應該是：

```text
gogh.exe
Mods\GoghUnlimitedText.dll
MelonLoader\
UserData\
```

不要放到 `Plugins`、`UserLibs` 或 `gogh_Data`。

### 第 5 步：確認成功

再次啟動 gogh，然後查看：

```text
MelonLoader\Logs\最新的.log
```

搜尋：

```text
GoghUnlimitedText 0.1.0 loaded.
```

看到這一行就代表 mod 已經載入。

## 設定

第一次啟動後，設定檔通常在：

```text
UserData\MelonPreferences.cfg
```

設定區段：

```toml
[GoghUnlimitedText]
Enabled = true
VerboseLog = false
```

- `Enabled = false`：暫時停用功能。
- `VerboseLog = true`：寫出每個 patch 和輸入欄位的詳細記錄；只有除錯時才需要開啟。

## 移除

關閉遊戲後，刪除：

```text
Mods\GoghUnlimitedText.dll
```

MelonLoader 不需要一起移除。若想完全移除 MelonLoader，請依照官方說明解除安裝。

## 常見問題

### 遊戲啟動但沒有作用

- 確認 DLL 在 `Mods`，不是 `Plugins`。
- 確認沒有把 ZIP 整包丟進去。
- 確認 MelonLoader 至少成功啟動過一次。
- 打開最新 log，搜尋 `GoghUnlimitedText`。

### 遊戲啟動失敗或閃退

關閉遊戲並先移除 `Mods\GoghUnlimitedText.dll`。若移除後能正常啟動，請將最新的 MelonLoader log 附在 Issue，不要貼密碼或私人資料。

gogh 更新後可能會更改內部類別名稱；此時 mod 可能需要更新。建議使用 gogh `3.2.3` 與 MelonLoader `0.7.3`。

### 為什麼文字還是看不到全部？

本 mod 解除的是輸入字數限制，不會把遊戲的 UI 欄位自動變高或變寬。輸入可以超過欄位顯示範圍，但畫面不一定能同時顯示所有文字。

## 開發者建置

需要：

- Windows
- .NET 8 SDK
- 已安裝 MelonLoader 的 gogh
- gogh 至少成功啟動一次

複製設定檔：

```powershell
Copy-Item Gogh.props.example Gogh.props
```

編輯 `Gogh.props`，把 `GoghDir` 設成含有 `gogh.exe` 的資料夾，然後建置：

```powershell
dotnet build GoghUnlimitedText.csproj -c Release
```

輸出位置：

```text
bin\Release\GoghUnlimitedText.dll
```

直接部署到本機遊戲：

```powershell
dotnet build GoghUnlimitedText.csproj -c Debug -p:DeployToGame=true
```

## 授權

本專案使用 MIT License。詳見 [LICENSE](LICENSE)。MelonLoader 是獨立的開源專案，請使用官方下載來源。
