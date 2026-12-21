namespace MosaicScreensaver;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        var (mode, secondArgument) = ParseArguments(args);

        switch (mode)
        {
            case "/c":
                // Configuration mode (also default when invoked with no arguments)
                Application.Run(new SettingsForm());
                break;

            case "/p":
                // Preview mode
                if (string.IsNullOrWhiteSpace(secondArgument))
                {
                    bool en = SettingsManager.LoadLanguage() == 1;
                    MessageBox.Show(
                        en ? "Missing preview window handle." : "缺少预览窗口句柄。",
                        en ? "Apple Music Artwork Screensaver" : "类MAC专辑封面屏保",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (!long.TryParse(secondArgument, out long handleValue) || handleValue <= 0)
                {
                    bool en = SettingsManager.LoadLanguage() == 1;
                    MessageBox.Show(
                        (en ? "Invalid preview window handle: " : "无效的预览窗口句柄：") + secondArgument,
                        en ? "Apple Music Artwork Screensaver" : "类MAC专辑封面屏保",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                Application.Run(new ScreensaverForm(new IntPtr(handleValue)));
                break;

            case "/s":
                // Full-screen mode
                ShowScreensaver();
                Application.Run();
                break;

            default:
                {
                    bool en = SettingsManager.LoadLanguage() == 1;
                    MessageBox.Show(
                        (en ? "Invalid command-line argument: " : "无效的命令行参数：") + mode,
                        en ? "Apple Music Artwork Screensaver" : "类MAC专辑封面屏保",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                break;
        }
    }

    internal static (string Mode, string? Argument) ParseArguments(string[] args)
    {
        if (args.Length == 0)
        {
            return ("/c", null);
        }

        string rawFirst = args[0].Trim();
        if (rawFirst.Length == 0)
        {
            return ("/c", null);
        }

        // Handle colon-separated arguments such as /c:1234567 or /P:1234567.
        if (rawFirst.Length >= 2 && rawFirst[0] == '/')
        {
            string mode = rawFirst[..2].ToLowerInvariant();
            string? argument = null;

            if (rawFirst.Length > 2)
            {
                if (rawFirst[2] == ':')
                {
                    argument = rawFirst[3..].Trim();
                }
                else
                {
                    return (rawFirst.ToLowerInvariant(), null);
                }
            }
            else if (args.Length > 1)
            {
                argument = args[1].Trim();
            }

            return (mode, argument);
        }

        return (rawFirst.ToLowerInvariant(), null);
    }

    static void ShowScreensaver()
    {
        foreach (Screen screen in Screen.AllScreens)
        {
            ScreensaverForm screensaver = new ScreensaverForm(screen.Bounds);
            screensaver.Show();
        }
    }
}
