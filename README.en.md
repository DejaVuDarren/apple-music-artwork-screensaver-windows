# Apple Music Artwork Screensaver for Windows

**简体中文: [README.md](README.md) | English**

**Current version: v1.0.0 · Windows x64**

A Windows screensaver (`类MAC专辑封面屏保`) that displays your locally cached Apple Music album artwork or a custom image folder as a customizable animated wall.

> **Upstream attribution:** Built upon [forestslin/mosaic-screensaver-windows v5.0.15](https://github.com/forestslin/mosaic-screensaver-windows/tree/v5.0.15) (MIT License). The upstream project created the Windows screensaver host, grid layout, 3D flip and flow animations, multi-monitor support, and WebView2 rendering framework. This project extends it with read-only local Apple Music artwork cache loading, switchable artwork sources, row count selection, and exit sign-in synchronization.

## Preview

![Screensaver preview using locally cached Apple Music album artwork](docs/preview-apple-music.jpg)

Screenshot captured on Windows using locally cached Apple Music album covers.

## Features

| Artwork source | How it works |
| --- | --- |
| Apple Music local cache | Reads the current Windows user's local `artwork.sqlite` index and adjacent `artwork` directory in read-only mode. Default source. |
| Custom image folder | Recursively scans a user-selected folder for `.jpg`, `.jpeg`, `.png`, `.webp`, `.gif`, and `.bmp` files. |
| Mixed mode | Combines artwork from both sources at launch. |

- **Animation modes:** 3D flip or left-to-right flow, with configurable speed (1–5) and row count (auto or 1–20).
- **Privacy-preserving:** Reads only local files; never modifies your library or uploads artwork.
- **Sign-in on exit:** Optionally locks the Windows workstation when exiting full-screen mode and syncs with the Windows screensaver sign-in setting.
- **Settings UI:** Currently localized in Simplified Chinese.

## Download & Install

1. Open the [latest release](https://github.com/DejaVuDarren/apple-music-artwork-screensaver-windows/releases/latest) and download the `win-x64.zip` asset (contains the `.scr` binary) or the `.scr` file directly. Do not download only `Source code (zip)`.
2. Extract and place the `.scr` file in a permanent location (for example, `C:\Screensavers`). Windows remembers this path after installation.
3. Right-click the `.scr` file and choose **Install** (on Windows 11, click **Show more options** first if needed). Select this screensaver and set the wait time in **Screen Saver Settings**.
4. Click **Settings** (or right-click the `.scr` file → **Configure**) to choose your artwork source, animation, row count, speed, and sign-in option, then click **Save**.

Requires **Windows x64** and **Microsoft Edge WebView2 Runtime**.

## Build from Source

Requires Windows, **.NET 8 SDK**, and **Microsoft Edge WebView2 Runtime**:

```powershell
dotnet publish .\MosaicScreensaver\MosaicScreensaver.csproj -c Release -r win-x64 --self-contained true
```

Rename `LeiMacAlbumScreensaver.exe` in the publish output directory to `LeiMacAlbumScreensaver.scr`, move it to a permanent folder, and install it via right-click → **Install**.

## Data, Compatibility & Troubleshooting

- The Apple Music source reads `%USERPROFILE%\Music\Apple Music\Apple Music Library.musiclibrary\artwork.sqlite` and its sibling `artwork` folder (read-only). Because this cache format is undocumented, future Apple Music updates may require adjustments.
- Only artwork already cached locally is shown; uncached cloud artwork is not downloaded.
- Runtime errors (if any) are appended to `%LOCALAPPDATA%\LeiMacAlbumScreensaver\logs\screensaver.log`.
- Prebuilt release binaries are unsigned.

## License

MIT License. See [LICENSE](LICENSE). This project is not affiliated with Apple or the upstream author.
