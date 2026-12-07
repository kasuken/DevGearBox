using System.Windows;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace DevGearbox.Services;

/// <summary>
/// App-wide, non-blocking notifications (toast-style snackbar) and status bar text.
/// </summary>
public static class Notifier
{
    private static ISnackbarService? _snackbar;
    private static Action<string>? _status;

    public static void Initialize(ISnackbarService snackbar, Action<string> status)
    {
        _snackbar = snackbar;
        _status = status;
    }

    public static void Status(string message) => _status?.Invoke(message);

    public static void Success(string message, string title = "Done") =>
        Show(title, message, ControlAppearance.Success, SymbolRegular.CheckmarkCircle24, TimeSpan.FromSeconds(2));

    public static void Info(string message, string title = "Info") =>
        Show(title, message, ControlAppearance.Secondary, SymbolRegular.Info24, TimeSpan.FromSeconds(3));

    public static void Error(string message, string title = "Something went wrong") =>
        Show(title, message, ControlAppearance.Danger, SymbolRegular.ErrorCircle24, TimeSpan.FromSeconds(5));

    /// <summary>Copies text to the clipboard and confirms it to the user.</summary>
    public static void CopyToClipboard(string? text, string what = "Value")
    {
        if (string.IsNullOrEmpty(text))
        {
            Info("Nothing to copy yet.");
            return;
        }

        try
        {
            Clipboard.SetText(text);
            Success($"{what} copied to clipboard.", "Copied");
        }
        catch (Exception ex)
        {
            Error($"Could not access the clipboard: {ex.Message}");
        }
    }

    private static void Show(string title, string message, ControlAppearance appearance, SymbolRegular icon, TimeSpan timeout)
    {
        _status?.Invoke(message);

        if (_snackbar is null)
        {
            if (appearance == ControlAppearance.Danger)
            {
                System.Windows.MessageBox.Show(message, "DevGearbox", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
            return;
        }

        _snackbar.Show(title, message, appearance, new SymbolIcon(icon), timeout);
    }
}
