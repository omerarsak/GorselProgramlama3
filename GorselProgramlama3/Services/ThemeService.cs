using Microsoft.Maui.Storage;

namespace GorselProgramlama3.Services;

public static class ThemeService
{
    private const string Key = "is_dark_theme";

    public static bool IsDark => Preferences.Get(Key, false);

    public static void ApplySavedTheme()
    {
        ApplyTheme(IsDark);
    }

    public static void ApplyTheme(bool isDark)
    {
        Preferences.Set(Key, isDark);
        Application.Current.UserAppTheme = isDark ? AppTheme.Dark : AppTheme.Light;
    }
}
