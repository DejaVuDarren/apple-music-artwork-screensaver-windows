using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace MosaicScreensaver;

public partial class ScreensaverForm : Form
{
    private const int MouseExitThresholdPx = 5;

    private static int exitRequested;
    private static readonly string SharedUserDataFolder = Path.Combine(
        Path.GetTempPath(),
        "MosaicScreensaver_WebView2_" + Environment.ProcessId);
    private static readonly object EnvLock = new();
    private static Task<CoreWebView2Environment>? sharedEnvironmentTask;
    private static bool cleanupRegistered;

    [DllImport("user32.dll")]
    private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(IntPtr hWnd, out Rectangle lpRect);

    private Point mouseLocation;
    private readonly bool previewMode;
    private readonly bool diagnosticHold = Environment.GetEnvironmentVariable("MOSAIC_DIAGNOSTIC_HOLD") == "1";
    private WebView2? webView;
    private System.Windows.Forms.Timer? exitTimer;

    public ScreensaverForm(Rectangle bounds)
    {
        InitializeComponent();
        InitScreensaver();
        this.Bounds = bounds;
    }

    public ScreensaverForm(IntPtr previewWndHandle)
    {
        InitializeComponent();
        previewMode = true;

        // Set the preview window as the parent of this window.
        SetParent(this.Handle, previewWndHandle);

        // Make this a child window so it will close when the parent dialog closes.
        SetWindowLong(this.Handle, -16, GetWindowLong(this.Handle, -16) | 0x40000000);

        // Place our window inside the parent.
        GetClientRect(previewWndHandle, out Rectangle parentRect);
        Size = parentRect.Size;
        Location = new Point(0, 0);

        InitScreensaver();
    }

    private void InitScreensaver()
    {
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.Manual;
        this.BackColor = Color.Black;

        if (!previewMode)
        {
            this.TopMost = true;
            mouseLocation = Cursor.Position;
            Cursor.Hide();
        }

        RegisterTempCleanup();

        webView = new WebView2 { Dock = DockStyle.Fill };
        this.Controls.Add(webView);
        InitializeAsync();
    }

    private static Task<CoreWebView2Environment> GetSharedEnvironmentAsync()
    {
        lock (EnvLock)
        {
            sharedEnvironmentTask ??= CoreWebView2Environment.CreateAsync(
                null,
                SharedUserDataFolder,
                new CoreWebView2EnvironmentOptions());
            return sharedEnvironmentTask;
        }
    }

    private static void RegisterTempCleanup()
    {
        lock (EnvLock)
        {
            if (cleanupRegistered) return;
            cleanupRegistered = true;
            Application.ApplicationExit += (_, _) => CleanupUserDataFolder();
            AppDomain.CurrentDomain.ProcessExit += (_, _) => CleanupUserDataFolder();
        }
    }

    private static void CleanupUserDataFolder()
    {
        try
        {
            if (Directory.Exists(SharedUserDataFolder))
            {
                Directory.Delete(SharedUserDataFolder, recursive: true);
            }
        }
        catch
        {
            // WebView2 child processes may briefly hold locks during shutdown.
        }
    }

    private async void InitializeAsync()
    {
        try
        {
            if (webView is null) return;

            var env = await GetSharedEnvironmentAsync();
            await webView.EnsureCoreWebView2Async(env);

            // Read only the selected source at each launch. Each local folder
            // gets its own virtual host; no private file path is sent to the page.
            int artworkSource = SettingsManager.LoadArtworkSource();
            var localArtworks = new List<string>();
            if (artworkSource is 0 or 2)
            {
                var (appleFolder, appleArtworks) = AppleMusicArtworkCatalog.Load();
                if (Directory.Exists(appleFolder))
                {
                    webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                        "applemusic.local", appleFolder,
                        CoreWebView2HostResourceAccessKind.Allow);
                }
                localArtworks.AddRange(appleArtworks);
            }
            if (artworkSource is 1 or 2)
            {
                string folder = SettingsManager.LoadArtworkFolder();
                var folderArtworks = FolderArtworkCatalog.Load(folder);
                if (folderArtworks.Count > 0)
                {
                    webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                        "userart.local", folder,
                        CoreWebView2HostResourceAccessKind.Allow);
                    localArtworks.AddRange(folderArtworks);
                }
            }

            int speed = SettingsManager.LoadFlipSpeed();
            int animType = SettingsManager.LoadAnimationType();
            int rowCount = SettingsManager.LoadRowCount();
            int uiLanguage = SettingsManager.LoadLanguage();
            bool allowDuplicates = SettingsManager.LoadAllowDuplicates();

            string initScript =
                "window.localMusicArtworks = " + JsonSerializer.Serialize(localArtworks) + ";" +
                $"window.flipSpeed = {speed};" +
                $"window.animationType = {animType};" +
                $"window.rowCount = {rowCount};" +
                $"window.uiLanguage = {uiLanguage};" +
                $"window.allowDuplicates = {(allowDuplicates ? "true" : "false")};";
            await webView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(initScript);

            string webDir = ResolveWebDirectory();
            if (webDir.Length > 0)
            {
                webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "app.local",
                    webDir,
                    CoreWebView2HostResourceAccessKind.Allow);
                webView.Source = new Uri("https://app.local/index.html");
            }
            else
            {
                throw new DirectoryNotFoundException("无法找到屏保页面资源目录 web。");
            }

            // Allow exiting screensaver via key, click, or mouse move inside WebView2.
            webView.WebMessageReceived += (_, args) =>
            {
                if (previewMode || diagnosticHold) return;
                string msg = args.TryGetWebMessageAsString();
                if (msg == "exit")
                {
                    ExitScreensaver();
                }
                else if (msg == "mousemove" && HasMouseMovedBeyondThreshold())
                {
                    ExitScreensaver();
                }
            };
        }
        catch (Exception ex)
        {
            DiagnosticLog.Error("WebView2 initialization failed", ex);
            bool en = SettingsManager.LoadLanguage() == 1;
            var errorLabel = new Label
            {
                Text = en
                    ? "WebView2 initialization failed: " + ex.Message + "\nPlease ensure Microsoft Edge WebView2 Runtime is installed."
                    : "WebView2 初始化失败：" + ex.Message + "\n请确认已安装 Microsoft Edge WebView2 Runtime。",
                ForeColor = Color.White,
                BackColor = Color.Black,
                AutoSize = true,
                Location = new Point(24, 24)
            };
            this.Controls.Add(errorLabel);
            errorLabel.BringToFront();
        }
    }

    private static string ResolveWebDirectory()
    {
        string appDir = AppDomain.CurrentDomain.BaseDirectory;
        string webDir = Path.Combine(appDir, "web");
        if (File.Exists(Path.Combine(webDir, "index.html")))
        {
            return webDir;
        }

        // Fallback for single-file .NET publish extraction folder.
        var extractedRoot = Path.Combine(Path.GetTempPath(), ".net", "LeiMacAlbumScreensaver");
        if (Directory.Exists(extractedRoot))
        {
            var extractedWeb = Directory.GetDirectories(extractedRoot)
                .OrderByDescending(Directory.GetLastWriteTimeUtc)
                .Select(dir => Path.Combine(dir, "web"))
                .FirstOrDefault(dir => File.Exists(Path.Combine(dir, "index.html")));
            if (extractedWeb is not null) return extractedWeb;
        }

        return string.Empty;
    }

    private bool HasMouseMovedBeyondThreshold()
    {
        return Math.Abs(mouseLocation.X - Cursor.Position.X) > MouseExitThresholdPx
            || Math.Abs(mouseLocation.Y - Cursor.Position.Y) > MouseExitThresholdPx;
    }

    private void ScreensaverForm_Load(object? sender, EventArgs e)
    {
        if (!previewMode && !diagnosticHold)
        {
            mouseLocation = Cursor.Position;

            this.MouseMove += ScreensaverForm_MouseMove;
            this.MouseClick += ScreensaverForm_MouseClick;
            this.KeyDown += ScreensaverForm_KeyDown;

            exitTimer = new System.Windows.Forms.Timer { Interval = 100 };
            exitTimer.Tick += (_, _) =>
            {
                if (HasMouseMovedBeyondThreshold())
                {
                    ExitScreensaver();
                }
            };
            exitTimer.Start();
        }
    }

    private void ScreensaverForm_MouseMove(object? sender, MouseEventArgs e)
    {
        if (!previewMode && !diagnosticHold && HasMouseMovedBeyondThreshold())
        {
            ExitScreensaver();
        }
    }

    private void ScreensaverForm_MouseClick(object? sender, MouseEventArgs e)
    {
        if (!previewMode && !diagnosticHold)
            ExitScreensaver();
    }

    private void ScreensaverForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (!previewMode && !diagnosticHold)
            ExitScreensaver();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        exitTimer?.Stop();
        exitTimer?.Dispose();
        exitTimer = null;
        webView?.Dispose();
        webView = null;
        if (!previewMode)
        {
            Cursor.Show();
        }
        base.OnFormClosed(e);
    }

    private void ExitScreensaver()
    {
        if (Interlocked.Exchange(ref exitRequested, 1) != 0) return;

        // The parent Windows settings dialog can write its earlier checkbox
        // state after our settings window closes. The app's saved choice also
        // locks the workstation on normal full-screen exits.
        if (SettingsManager.LoadRequireSignIn()
            && !WindowsScreenSaverSecurity.LockWorkStationOnExit())
        {
            bool en = SettingsManager.LoadLanguage() == 1;
            MessageBox.Show(
                en ? "Unable to lock Windows. Please press Win+L manually and check system settings."
                   : "无法锁定 Windows。请使用 Win+L 手动锁定后再检查系统设置。",
                en ? "Sign-in on Exit" : "屏保登录验证",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Interlocked.Exchange(ref exitRequested, 0);
            return;
        }

        Application.Exit();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();
        this.AutoScaleMode = AutoScaleMode.None;
        this.ClientSize = new Size(800, 450);
        this.Name = "ScreensaverForm";
        this.Text = "类MAC专辑封面屏保";
        this.Load += ScreensaverForm_Load;
        this.ResumeLayout(false);
    }
}
