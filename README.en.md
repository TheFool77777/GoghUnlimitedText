# GoghUnlimitedText

An unofficial MelonLoader mod that removes the character limits from text fields in **gogh: Focus with Your Avatar**.

It targets chat, profile, and mission input fields. It does not include gogh, MelonLoader, Unity files, or any other game files.

[繁體中文](README.md) · [简体中文](README.zh-CN.md) · [English](README.en.md) · [日本語](README.ja.md)

## What it does

- Removes TMP and uGUI `characterLimit` values.
- Stops gogh from applying a new limit when a chat field is initialized.
- Prevents the mission input from rejecting or shortening long strings.
- Scans every two seconds so fields created by later scenes are also handled.

This removes client-side input limits only. The server may still reject very long messages, and text can extend beyond the visible UI area.

## Download

Download the latest `GoghUnlimitedText.zip` from [Releases](https://github.com/TheFool77777/GoghUnlimitedText/releases).

For normal installation, you only need `GoghUnlimitedText.dll` from the ZIP. Do not install the `Source code` archive, and do not put the DLL in `Plugins`.

## Installation (Windows / Steam)

### 1. Find the gogh folder

In Steam Library, right-click **gogh: Focus with Your Avatar** → **Manage** → **Browse local files**. The correct folder contains `gogh.exe`.

### 2. Install MelonLoader

The easiest method is the official installer:

1. Download the latest installer from [MelonLoader Installer Releases](https://github.com/LavaGang/MelonLoader.Installer/releases).
2. Close gogh completely.
3. Run the installer and select `gogh.exe`.
4. Select MelonLoader `0.7.3` and click **Install**.
5. Close the installer when it finishes.

Official download pages:

- [MelonLoader Installer](https://github.com/LavaGang/MelonLoader.Installer/releases)
- [MelonLoader Releases](https://github.com/LavaGang/MelonLoader/releases)

If the installer does not work, download the `v0.7.3` archive and extract its `MelonLoader` folder, `version.dll`, and `dobby.dll` beside `gogh.exe`. The installer is recommended for beginners.

### 3. Launch gogh once

Start gogh from Steam, wait until the main menu appears, wait about 10 seconds, and close the game normally. MelonLoader will generate the `Mods`, `UserData`, log, and IL2CPP folders. A slow first launch is normal.

### 4. Install the mod

Open the `Mods` folder beside `gogh.exe` and copy `GoghUnlimitedText.dll` into it:

```text
gogh.exe
Mods\GoghUnlimitedText.dll
MelonLoader\
UserData\
```

Do not put it in `Plugins`, `UserLibs`, or `gogh_Data`.

### 5. Verify the installation

Start gogh again. Open the newest file in `MelonLoader\Logs\` and search for:

```text
GoghUnlimitedText 0.1.0 loaded.
```

That line confirms that the mod loaded.

## Configuration

The configuration file is usually:

```text
UserData\MelonPreferences.cfg
```

```toml
[GoghUnlimitedText]
Enabled = true
VerboseLog = false
```

Set `Enabled = false` to disable the mod. Set `VerboseLog = true` only when troubleshooting.

## Uninstall and troubleshooting

Close the game and delete `Mods\GoghUnlimitedText.dll`. MelonLoader does not need to be removed.

If nothing changes, confirm that the DLL is in `Mods`, that MelonLoader has successfully launched once, and that the latest log contains `GoghUnlimitedText`. If the game crashes, remove the DLL first and attach the latest log to a GitHub Issue without passwords or private data.

Game updates can rename internal classes and may require a mod update. The tested combination is gogh `3.2.3` with MelonLoader `0.7.3`.

## Building from source

You need Windows, the .NET 8 SDK, a MelonLoader-installed copy of gogh, and one successful launch of the game. Copy `Gogh.props.example` to `Gogh.props`, set `GoghDir`, then run:

```powershell
dotnet build GoghUnlimitedText.csproj -c Release
```

The DLL is written to `bin\Release\GoghUnlimitedText.dll`. Use `-p:DeployToGame=true` to copy it into the local `Mods` folder.

## License

MIT License. See [LICENSE](LICENSE). Download MelonLoader from its official project only.
