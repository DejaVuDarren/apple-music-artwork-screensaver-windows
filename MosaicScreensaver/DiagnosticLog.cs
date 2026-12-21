using System.Text;

namespace MosaicScreensaver;

internal static class DiagnosticLog
{
    private static readonly object SyncLock = new();

    private static string LogFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "LeiMacAlbumScreensaver", "logs", "screensaver.log");

    internal static void Error(string context, Exception ex)
    {
        Write("ERROR", $"{context}: {ex.GetType().Name}: {ex.Message}");
    }

    internal static void Info(string message)
    {
        Write("INFO", message);
    }

    private static void Write(string level, string message)
    {
        try
        {
            var path = LogFilePath;
            var dir = Path.GetDirectoryName(path);
            if (string.IsNullOrEmpty(dir)) return;

            lock (SyncLock)
            {
                Directory.CreateDirectory(dir);
                var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}{Environment.NewLine}";
                File.AppendAllText(path, line, Encoding.UTF8);
            }
        }
        catch
        {
            // Logging must never crash the screensaver.
        }
    }
}
