# AlbumWall · 类MAC专辑封面屏保

**简体中文 | [English](README.en.md)**

**当前版本：v1.1.1 · Windows x64 · MIT License**

在 Windows 上将 Apple Music 本地缓存封面或自选图片文件夹展示为动态专辑墙屏保。零后台常驻，纯本地读取，无联网上传。

![AlbumWall 运行效果预览](docs/preview-apple-music.jpg)

## 核心功能

- **多封面来源**：支持 **Apple Music 本地缓存**（只读解析）、**自选图片文件夹**（递归扫描 JPG/JPEG/PNG/WebP/GIF/BMP）及**混合模式**。
- **两种动态效果**：**3D 翻转** / **从左向右流动**，支持 **1–5 档速度**、**自动或 1–20 行**布局。
- **重复控制**：可选**允许 / 尽量避免**同屏重复显示封面。
- **安全与轻量**：可选退出屏保时锁定 Windows 并同步系统设置；**无后台常驻进程**，不修改或上传任何资料库与图片。
- **双语界面**：设置窗口支持 **简体中文 / English** 实时切换。

## 安装与使用

1. 前往 [Releases 最新版](https://github.com/DejaVuDarren/apple-music-artwork-screensaver-windows/releases/latest) 下载 `AlbumWall-v1.1.1-win-x64.zip`（内含 `AlbumWall.scr`），或直接下载 `.scr`。
2. 解压后将 `AlbumWall.scr` 放到固定目录（如 `C:\Screensavers`），安装后请勿移动。
3. 右键 `AlbumWall.scr` → **安装**（Win11 若未显示，先点 **显示更多选项**）。
4. 在 Windows **屏幕保护程序设置** 中选择 **`AlbumWall`**，点击 **设置** 即可配置来源、动画、行数、重复策略、语言与登录锁定。

> 系统要求：支持 .NET 10 的 [Windows x64 版本](https://learn.microsoft.com/zh-cn/dotnet/core/install/windows#supported-versions) 与 Microsoft Edge WebView2 Runtime。程序自带 .NET 10 运行时，无须另行安装 .NET。发行程序未经代码签名。

## 从源码构建

需要 Windows、**.NET 10 SDK** 与 WebView2 Runtime：

```powershell
dotnet publish .\MosaicScreensaver\MosaicScreensaver.csproj -c Release -r win-x64 --self-contained true -o .\publish
```

将 `.\publish\AlbumWall.exe` 重命名为 `AlbumWall.scr` 即可安装使用。

## 兼容性与日志

- Apple Music 来源只读访问 `%USERPROFILE%\Music\Apple Music\Apple Music Library.musiclibrary\artwork.sqlite` 与相邻 `artwork` 文件夹；仅显示已缓存在本机的封面。
- 异常诊断日志（仅出错时生成）：`%LOCALAPPDATA%\AlbumWall\logs\screensaver.log`。

## 致谢与许可

基于 [forestslin/mosaic-screensaver-windows v5.0.15](https://github.com/forestslin/mosaic-screensaver-windows/tree/v5.0.15)（MIT License）开发，感谢原作者提供屏保框架与动画基础。本项目以 [MIT License](LICENSE) 开源，与 Apple 或原作者无隶属关系。
