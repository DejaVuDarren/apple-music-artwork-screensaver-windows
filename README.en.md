# AlbumWall · Apple Music Artwork Screensaver for Windows

**简体中文: [README.md](README.md) | English**

**Current version: v1.1.1 · Windows x64 · MIT License**

A lightweight Windows screensaver that displays locally cached Apple Music album artwork or a custom image folder as an animated album wall. Zero background daemons, read-only local access, no uploads.

![AlbumWall preview using locally cached Apple Music album artwork](docs/preview-apple-music.jpg)

## Highlights

- **Flexible artwork sources**: **Apple Music local cache** (read-only), **custom image folder** (recursive JPG/JPEG/PNG/WebP/GIF/BMP), or **mixed mode**.
- **Customizable motion & layout**: **3D Flip** or **Left-to-Right Flow**, **speed 1–5**, and **auto or 1–20 rows**.
- **Duplicate control**: Choose whether to **allow** or **avoid** duplicate artwork on screen.
- **Private & lightweight**: Optional **Windows lock-on-exit** synced with system screensaver security; **no background process** when idle; never modifies or uploads your files.
- **Bilingual UI**: Switch between **English** and **简体中文** live in Settings.

## Install

1. Download `AlbumWall-v1.1.1-win-x64.zip` (contains `AlbumWall.scr`) or the `.scr` file from the [latest release](https://github.com/DejaVuDarren/apple-music-artwork-screensaver-windows/releases/latest).
2. Extract `AlbumWall.scr` to a permanent folder (e.g., `C:\Screensavers`). Do not move it after installing.
3. Right-click `AlbumWall.scr` → **Install** (on Windows 11, click **Show more options** first if needed).
4. Select **`AlbumWall`** in **Screen Saver Settings** and click **Settings** to configure your source, animation, layout, language, and sign-in lock.

> Requires a [.NET 10-supported version of Windows x64](https://learn.microsoft.com/en-us/dotnet/core/install/windows#supported-versions) and Microsoft Edge WebView2 Runtime. The .NET 10 runtime is bundled; no separate .NET installation is needed. Prebuilt binaries are unsigned.

## Build from Source

Requires Windows, **.NET 10 SDK**, and WebView2 Runtime:

```powershell
dotnet publish .\MosaicScreensaver\MosaicScreensaver.csproj -c Release -r win-x64 --self-contained true -o .\publish
```

Rename `.\publish\AlbumWall.exe` to `AlbumWall.scr` and install it via right-click → **Install**.

## Compatibility & Logs

- The Apple Music source reads `%USERPROFILE%\Music\Apple Music\Apple Music Library.musiclibrary\artwork.sqlite` and its sibling `artwork` folder in read-only mode. Only locally cached covers are displayed.
- Diagnostic errors (written only on failure): `%LOCALAPPDATA%\AlbumWall\logs\screensaver.log`.

## Attribution & License

Built upon [forestslin/mosaic-screensaver-windows v5.0.15](https://github.com/forestslin/mosaic-screensaver-windows/tree/v5.0.15) (MIT License). Released under the [MIT License](LICENSE). Not affiliated with Apple or the upstream author.
