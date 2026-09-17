# GoghUnlimitedText

让 **gogh: Focus with Your Avatar** 的聊天、个人资料和任务输入框不再被游戏的字数限制拦住。

这是非官方 MelonLoader mod，不是 gogh 官方功能，也不包含游戏文件。

[繁體中文](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md) · [日本語](README.ja.md)

## 功能

- 移除 TMP / uGUI 输入框的 `characterLimit`。
- 解除聊天输入框反复设置的长度限制。
- 解除任务输入框的超长检查和自动缩短。
- 每 2 秒检查新加载的场景，处理之后出现的输入框。

这是“客户端输入限制解除”。服务器仍可能拒绝过长消息，过长文字也可能超出界面显示范围。

## 下载

请到 [Releases](https://github.com/TheFool77777/GoghUnlimitedText/releases) 下载最新的 `GoghUnlimitedText.zip`。

普通用户只需要 ZIP 里的 `GoghUnlimitedText.dll`。不要下载 `Source code` 安装，也不要把 DLL 放进 `Plugins`。

## 安装教程（Windows / Steam）

### 1. 找到 gogh 文件夹

在 Steam 收藏库中右键 **gogh: Focus with Your Avatar** →「管理」→「浏览本地文件」。看到 `gogh.exe` 的文件夹就是游戏文件夹。

### 2. 安装 MelonLoader

推荐使用官方安装器：

1. 从 [MelonLoader Installer Releases](https://github.com/LavaGang/MelonLoader.Installer/releases) 下载最新安装器。
2. 关闭 gogh。
3. 运行安装器并选择 `gogh.exe`。
4. 选择 MelonLoader `0.7.3`，点击 Install。
5. 完成后关闭安装器。

官方版本页面：[MelonLoader Releases](https://github.com/LavaGang/MelonLoader/releases)。如果安装器不能用，可以下载 `v0.7.3` 的 ZIP，把其中的 `MelonLoader` 文件夹、`version.dll` 和 `dobby.dll` 解压到 `gogh.exe` 所在位置。普通用户建议使用安装器。

### 3. 第一次启动

从 Steam 启动 gogh，进入主菜单后等待约 10 秒，再正常退出。MelonLoader 会生成 `Mods`、`UserData`、日志和 IL2CPP 文件；第一次启动较慢是正常的。

### 4. 放入 mod

打开游戏目录下的 `Mods` 文件夹，把 Release ZIP 里的 `GoghUnlimitedText.dll` 放进去：

```text
gogh.exe
Mods\GoghUnlimitedText.dll
MelonLoader\
UserData\
```

不要放到 `Plugins`、`UserLibs` 或 `gogh_Data`。

### 5. 检查是否成功

再次启动游戏，打开 `MelonLoader\Logs\` 中最新的日志，搜索：

```text
GoghUnlimitedText 0.1.0 loaded.
```

看到这行就表示加载成功。

## 设置

文件：`UserData\MelonPreferences.cfg`

```toml
[GoghUnlimitedText]
Enabled = true
VerboseLog = false
```

把 `Enabled` 改为 `false` 可停用；`VerboseLog` 只建议排查问题时开启。

## 卸载与排错

关闭游戏后删除 `Mods\GoghUnlimitedText.dll` 即可卸载，MelonLoader 不需要一起删除。

如果没有效果，确认 DLL 在 `Mods`、MelonLoader 曾经成功启动，并检查最新日志。如果闪退，先移除 DLL；之后可以在 GitHub Issue 附上日志，但不要上传密码或私人资料。

游戏更新后可能修改内部类名，导致 mod 需要更新。建议使用 gogh `3.2.3` 与 MelonLoader `0.7.3`。

## 开发者建置

需要 Windows、.NET 8 SDK、已安装 MelonLoader 的 gogh，并且游戏至少启动过一次。复制 `Gogh.props.example` 为 `Gogh.props`，设置游戏目录后运行：

```powershell
dotnet build GoghUnlimitedText.csproj -c Release
```

输出在 `bin\Release\GoghUnlimitedText.dll`。详见英文版或繁体中文版说明。

## 授权

MIT License，见 [LICENSE](LICENSE)。MelonLoader 请从官方来源下载。
