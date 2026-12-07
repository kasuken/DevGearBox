using System.IO;
using System.Text.Json;

namespace DevGearbox.Services;

public enum AppThemePreference
{
    System,
    Light,
    Dark
}

/// <summary>
/// Persists small UI preferences to %LOCALAPPDATA%\DevGearbox\settings.json. Local only.
/// </summary>
public sealed class AppSettings
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DevGearbox", "settings.json");

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public AppThemePreference Theme { get; set; } = AppThemePreference.System;
    public string? LastToolId { get; set; }
    public bool SidebarCollapsed { get; set; }

    public static AppSettings Current { get; } = Load();

    private static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath)) ?? new AppSettings();
            }
        }
        catch
        {
            // Corrupt settings should never block startup.
        }

        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this, JsonOptions));
        }
        catch
        {
            // Preferences are best-effort.
        }
    }
}
