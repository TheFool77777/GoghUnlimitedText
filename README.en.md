# GoghUnlimitedText

> Type freely in gogh.
> Chat, profiles, and tasks are no longer stopped by the game's built-in text limit.

[![Latest Release](https://img.shields.io/github/v/release/TheFool77777/GoghUnlimitedText?display_name=tag&style=flat-square)](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/TheFool77777/GoghUnlimitedText/total?style=flat-square)](https://github.com/TheFool77777/GoghUnlimitedText/releases)
[![License](https://img.shields.io/badge/license-MIT-6f42c1?style=flat-square)](LICENSE)

**[Download ZIP](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.zip)　·　[View all releases](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest)**

![GoghUnlimitedText in use](docs/cover.png)

This is the result: the text field keeps accepting your full message instead of stopping at the original character limit.

Actual in-game view:

![In-game text input field](docs/demo.png)

[繁體中文](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md) · [日本語](README.ja.md)

## What is it?

GoghUnlimitedText is a small text-input mod for **gogh: Focus with Your Avatar**.

Install MelonLoader, place `GoghUnlimitedText.dll` in `Mods`, and launch the game. That is all.

## Installation

### Step 1: Install MelonLoader

1. Open the [official MelonLoader Installer downloads](https://github.com/LavaGang/MelonLoader.Installer/releases).
2. Download and open the installer.
3. Select gogh's `gogh.exe`.
4. Choose **MelonLoader 0.7.3** and click **Install**.

### Step 2: Launch the game once

Launch gogh from Steam, wait for the main screen, then close the game.

This creates the `Mods` folder automatically.

### Step 3: Add the DLL

1. Open the [GoghUnlimitedText Releases](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest) page and download `GoghUnlimitedText.zip`.
2. Extract the ZIP.
3. Copy `GoghUnlimitedText.dll` into gogh's `Mods` folder.
4. Launch the game again. Done.

Find the game folder from Steam:

**Library → right-click gogh → Manage → Browse local files**

The final path should look like this:

```text
gogh folder\Mods\GoghUnlimitedText.dll
```

## Downloads

- [Download the latest ZIP](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.zip)
- [Download the DLL](https://github.com/TheFool77777/GoghUnlimitedText/releases/latest/download/GoghUnlimitedText.dll)
- [Download MelonLoader Installer](https://github.com/LavaGang/MelonLoader.Installer/releases)

## Check that it works

Open the game and type a long message in chat, your profile, or a task field. If the text is no longer cut off, the mod is working.

You can also open `MelonLoader\Logs` and search for:

```text
GoghUnlimitedText 0.2.0 loaded.
```

## Troubleshooting

### I cannot find the Mods folder

Launch the game once with MelonLoader, reach the main screen, and close it. The folder will be created automatically.

### The mod does not work

Make sure the file is here:

```text
Mods\GoghUnlimitedText.dll
```

Then launch the game again.

### The text field did not get bigger

The mod removes the input limit. The game's original field size stays the same, but you can still enter the full text.

## Uninstall

Close the game and delete this file:

```text
Mods\GoghUnlimitedText.dll
```

## More mods

Other gogh mods. They all install the same way — drop the DLLs into the same `Mods` folder and use them together:

| Mod | What it does | Download |
|---|---|---|
| [GoghShaders](https://github.com/TheFool77777/GoghShaders) | A prettier sky, sea and lighting, plus two new weathers: snow and fireworks | [ZIP](https://github.com/TheFool77777/GoghShaders/releases/latest/download/GoghShaders.zip) |
| [GoghOptimizer](https://github.com/TheFool77777/GoghOptimizer) | Makes the game smoother and lighter: higher FPS, faster room loading, and a few official bugs fixed | [ZIP](https://github.com/TheFool77777/GoghOptimizer/releases/latest/download/GoghOptimizer.zip) |
| [freecam](https://github.com/TheFool77777/freecam) | Lifts the room camera bounds so you can zoom out and move freely, in solo and multiplayer rooms | [ZIP](https://github.com/TheFool77777/freecam/releases/latest/download/freecam.zip) |
| [GoghPetChat](https://github.com/TheFool77777/GoghPetChat) | Shows your and your roommates' missions above the desktop companion; click yours to edit it | [ZIP](https://github.com/TheFool77777/GoghPetChat/releases/latest/download/GoghPetChat.zip) |

## Author

**TheFool77777**

## License

[MIT License](LICENSE)
