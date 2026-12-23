# GoghUnlimitedText

> 让 gogh 的文字输入自由到底。
> 聊天、个人资料、任务内容，想打多少就打多少。

[![Latest Release](https://img.shields.io/github/v/release/TheFool77777/GoghUnlimitedText?display_name=tag&style=flat-square)](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/TheFool77777/GoghUnlimitedText/total?style=flat-square)](https://github.com/TheFool77777/GoghUnlimitedText/releases)
[![License](https://img.shields.io/badge/license-MIT-6f42c1?style=flat-square)](LICENSE)

**[立即下载 ZIP](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.zip)　·　[查看完整下载页](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest)**

![GoghUnlimitedText 使用画面](docs/cover.png)

上图就是这个模组的效果：文字框不再被原本的字数限制卡住。

实际游戏画面：

![游戏中的文字输入框](docs/demo.png)

[繁體中文](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md) · [日本語](README.ja.md)

## 这是什么？

GoghUnlimitedText 是一个让 gogh 可以自由输入长文字的小模组。

安装很简单：装好 MelonLoader，把 `GoghUnlimitedText.dll` 放进 `Mods`，然后启动游戏。

## 安装方法

### 第 1 步：安装 MelonLoader

1. 打开 [MelonLoader Installer 官方下载页](https://github.com/LavaGang/MelonLoader.Installer/releases)。
2. 下载并打开安装器。
3. 在安装器中选择 gogh 的 `gogh.exe`。
4. 版本选择 **MelonLoader 0.7.3**，点击 **Install**。

### 第 2 步：启动一次游戏

从 Steam 启动 gogh，看到游戏主画面后关闭游戏。

这一步会自动建立 `Mods` 文件夹。

### 第 3 步：放入 DLL

1. 到 [GoghUnlimitedText Releases](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest) 下载 `GoghUnlimitedText.zip`。
2. 解压 ZIP。
3. 把里面的 `GoghUnlimitedText.dll` 放进 gogh 文件夹的 `Mods`。
4. 再次启动游戏，完成。

游戏文件夹可以从 Steam 找到：

**库 → 右键 gogh → 管理 → 浏览本地文件**

放好后，文件位置是：

```text
gogh 文件夹\Mods\GoghUnlimitedText.dll
```

## 下载

- [下载最新 ZIP](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.zip)
- [下载 DLL](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.dll)
- [MelonLoader Installer 官方下载](https://github.com/LavaGang/MelonLoader.Installer/releases)

## 确认成功

启动游戏后，在聊天、个人资料或任务框里输入一长串文字。只要不再被字数上限截断，就说明安装成功。

也可以在 `MelonLoader\Logs` 中搜索：

```text
GoghUnlimitedText 0.2.0 loaded.
```

## 常见问题

### 找不到 Mods 文件夹

先用 MelonLoader 启动一次游戏，看到主画面后关闭，`Mods` 就会出现。

### 安装后没有效果

确认 `GoghUnlimitedText.dll` 放在：

```text
Mods\GoghUnlimitedText.dll
```

然后重新启动游戏。

### 文字很多，但输入框看起来没有变大

模组会解除输入长度限制，游戏原本的输入框外观保持不变。你仍然可以输入完整内容。

## 卸载

关闭游戏，删除这个文件即可：

```text
Mods\GoghUnlimitedText.dll
```

## 其他模组

其他 gogh 模组，安装方式都一样，把 DLL 放进同一个 `Mods` 文件夹就能一起使用：

| 模组 | 内容 | 下载 |
|---|---|---|
| [GoghShaders](https://github.com/TheFool77777/GoghShaders) | 更漂亮的天空、海和灯光，还多了下雪和烟火两种天气 | [ZIP](https://github.com/TheFool77777/GoghShaders/releases/latest/download/GoghShaders.zip) |
| [GoghOptimizer](https://github.com/TheFool77777/GoghOptimizer) | 让游戏更顺、更省资源，帧数更高、进房间更快，还修了几个官方小问题 | [ZIP](https://github.com/TheFool77777/GoghOptimizer/releases/latest/download/GoghOptimizer.zip) |
| [freecam](https://github.com/TheFool77777/freecam) | 突破房间的镜头边界，单人房与多人房都能自由拉远、移动视角 | [ZIP](https://github.com/TheFool77777/freecam/releases/latest/download/freecam.zip) |
| [GoghPetChat](https://github.com/TheFool77777/GoghPetChat) | 桌宠模式头上显示自己和室友的任务，点一下就能直接修改 | [ZIP](https://github.com/TheFool77777/GoghPetChat/releases/latest/download/GoghPetChat.zip) |

## 作者

**TheFool77777**

## 许可证

[MIT License](LICENSE)
