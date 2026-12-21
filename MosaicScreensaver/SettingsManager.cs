using System.Globalization;
using Microsoft.Win32;

namespace MosaicScreensaver;

public static class SettingsManager
{
    private const string RegistryKeyPath = @"Software\MosaicScreensaver";
    private const string FlipSpeedValueName = "FlipSpeed";
    private const string DisplayModeValueName = "DisplayMode";
    private const string AnimationTypeValueName = "AnimationType";
    private const string RowCountValueName = "RowCount";
    private const string RequireSignInValueName = "RequireSignIn";
    private const string ArtworkSourceValueName = "ArtworkSource";
    private const string ArtworkFolderValueName = "ArtworkFolder";
    private const string LanguageValueName = "Language";
    private const string AllowDuplicatesValueName = "AllowDuplicates";

    public static bool LoadAllowDuplicates()
    {
        return LoadInt(AllowDuplicatesValueName, 0, 1, 0) != 0;
    }

    public static void SaveAllowDuplicates(bool allow)
    {
        SaveDWord(AllowDuplicatesValueName, allow ? 1 : 0);
    }

    // 0 = Simplified Chinese, 1 = English.
    public static int LoadLanguage()
    {
        int defaultLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("zh", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
        return LoadInt(LanguageValueName, 0, 1, defaultLang);
    }

    public static void SaveLanguage(int language)
    {
        if (language < 0 || language > 1) throw new ArgumentOutOfRangeException(nameof(language));
        SaveDWord(LanguageValueName, language);
    }

    // 0 = Apple Music cache, 1 = selected folder, 2 = both.
    public static int LoadArtworkSource()
    {
        return LoadInt(ArtworkSourceValueName, 0, 2, 0);
    }

    public static void SaveArtworkSource(int source)
    {
        if (source < 0 || source > 2) throw new ArgumentOutOfRangeException(nameof(source));
        SaveDWord(ArtworkSourceValueName, source);
    }

    public static string LoadArtworkFolder()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath);
            return key?.GetValue(ArtworkFolderValueName) as string ?? string.Empty;
        }
        catch (Exception ex)
        {
            DiagnosticLog.Error("Failed to read ArtworkFolder", ex);
            return string.Empty;
        }
    }

    public static void SaveArtworkFolder(string folder)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RegistryKeyPath);
            key?.SetValue(ArtworkFolderValueName, folder, RegistryValueKind.String);
        }
        catch (Exception ex)
        {
            DiagnosticLog.Error("Failed to save ArtworkFolder", ex);
        }
    }

    public static bool LoadRequireSignIn()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath);
            var saved = key?.GetValue(RequireSignInValueName);
            if (saved is not null)
                return int.TryParse(saved.ToString(), out int value) && value != 0;
        }
        catch (Exception ex)
        {
            DiagnosticLog.Error("Failed to read RequireSignIn", ex);
        }

        // Existing installs used the Windows preference without an app-specific value.
        return WindowsScreenSaverSecurity.IsEnabled();
    }

    public static void SaveRequireSignIn(bool enabled)
    {
        SaveDWord(RequireSignInValueName, enabled ? 1 : 0);
    }

    public static int LoadRowCount()
    {
        return LoadInt(RowCountValueName, 0, 20, 0);
    }

    public static void SaveRowCount(int value)
    {
        if (value < 0 || value > 20) throw new ArgumentOutOfRangeException(nameof(value));
        SaveDWord(RowCountValueName, value);
    }

    public static int LoadDisplayMode()
    {
        return LoadInt(DisplayModeValueName, 0, 4, 0);
    }

    public static void SaveDisplayMode(int mode)
    {
        SaveDWord(DisplayModeValueName, mode);
    }

    public static int LoadFlipSpeed()
    {
        return LoadInt(FlipSpeedValueName, 1, 5, 3);
    }

    public static void SaveFlipSpeed(int speed)
    {
        if (speed < 1 || speed > 5) throw new ArgumentOutOfRangeException(nameof(speed));
        SaveDWord(FlipSpeedValueName, speed);
    }

    // 0 = 3D Flip, 1 = Flow
    public static int LoadAnimationType()
    {
        return LoadInt(AnimationTypeValueName, 0, 1, 0);
    }

    public static void SaveAnimationType(int mode)
    {
        if (mode < 0 || mode > 1) throw new ArgumentOutOfRangeException(nameof(mode));
        SaveDWord(AnimationTypeValueName, mode);
    }

    private static int LoadInt(string valueName, int min, int max, int fallback)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath);
            if (int.TryParse(key?.GetValue(valueName)?.ToString(), out int value)
                && value >= min && value <= max)
            {
                return value;
            }
        }
        catch (Exception ex)
        {
            DiagnosticLog.Error($"Failed to read {valueName}", ex);
        }

        return fallback;
    }

    private static void SaveDWord(string valueName, int value)
    {
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RegistryKeyPath);
            key?.SetValue(valueName, value, RegistryValueKind.DWord);
        }
        catch (Exception ex)
        {
            DiagnosticLog.Error($"Failed to save {valueName}", ex);
        }
    }
}
