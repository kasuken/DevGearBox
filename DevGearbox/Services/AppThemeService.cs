using System.Windows;
using System.Windows.Media;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace DevGearbox.Services;

/// <summary>
/// Applies the Light / Dark / System theme and the DevGearbox brand accent.
/// </summary>
public static class AppThemeService
{
    private static readonly Color BrandAccent = Color.FromRgb(0x25, 0x63, 0xEB);
    private static Window? _watchedWindow;
    private static bool _subscribed;

    public static void Apply(AppThemePreference preference, Window? window = null)
    {
        window ??= Application.Current?.MainWindow;

        if (!_subscribed)
        {
            // Keep the brand accent when the OS theme flips while following System.
            ApplicationThemeManager.Changed += (_, _) => ApplyAccent();
            _subscribed = true;
        }

        if (_watchedWindow is not null)
        {
            SystemThemeWatcher.UnWatch(_watchedWindow);
            _watchedWindow = null;
        }

        switch (preference)
        {
            case AppThemePreference.Light:
                ApplicationThemeManager.Apply(ApplicationTheme.Light, WindowBackdropType.Mica, false);
                break;
            case AppThemePreference.Dark:
                ApplicationThemeManager.Apply(ApplicationTheme.Dark, WindowBackdropType.Mica, false);
                break;
            default:
                ApplicationThemeManager.ApplySystemTheme(false);
                if (window is not null)
                {
                    SystemThemeWatcher.Watch(window, WindowBackdropType.Mica, false);
                    _watchedWindow = window;
                }
                break;
        }

        ApplyAccent();
    }

    public static void ApplyAccent()
    {
        ApplicationAccentColorManager.Apply(BrandAccent, ApplicationThemeManager.GetAppTheme());

        // Theme dictionaries bake accent-button brushes from the OS accent; re-point them to the brand accent.
        var resources = Application.Current.Resources;
        resources["AccentButtonBackground"] = resources["AccentFillColorDefaultBrush"];
        resources["AccentButtonBackgroundPointerOver"] = resources["AccentFillColorSecondaryBrush"];
        resources["AccentButtonBackgroundPressed"] = resources["AccentFillColorTertiaryBrush"];
        resources["AccentButtonForeground"] = resources["TextOnAccentFillColorPrimaryBrush"];
        resources["AccentButtonForegroundPointerOver"] = resources["TextOnAccentFillColorPrimaryBrush"];
        resources["AccentButtonForegroundPressed"] = resources["TextOnAccentFillColorSecondaryBrush"];
    }

    public static AppThemePreference Next(AppThemePreference current) => current switch
    {
        AppThemePreference.System => AppThemePreference.Light,
        AppThemePreference.Light => AppThemePreference.Dark,
        _ => AppThemePreference.System
    };
}
