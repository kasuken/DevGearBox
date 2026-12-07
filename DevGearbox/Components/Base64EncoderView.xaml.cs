using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;

namespace DevGearbox.Components;

public partial class Base64EncoderView : UserControl
{
    // Sentinel returned by Utils.Base64Converter.Decode for malformed input.
    private const string InvalidBase64Result = "Invalid Base64 string";

    public Base64EncoderView()
    {
        InitializeComponent();
    }

    private void EncodeBase64_Click(object sender, RoutedEventArgs e)
    {
        ToolActionHelper.SetOutput(Base64Output, () => Utils.Base64Converter.Encode(Base64Input.Text));
    }

    private void DecodeBase64_Click(object sender, RoutedEventArgs e)
    {
        ToolActionHelper.SetOutput(Base64Output, () =>
        {
            var result = Utils.Base64Converter.Decode(Base64Input.Text.Trim());
            if (result == InvalidBase64Result)
            {
                throw new System.FormatException("The input is not valid Base64.");
            }

            return result;
        });
    }

    private void Swap_Click(object sender, RoutedEventArgs e)
    {
        Base64Input.Text = Base64Output.Text;
        Base64Output.Text = string.Empty;
        Base64Input.Focus();
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        Base64Input.Text = string.Empty;
        Base64Output.Text = string.Empty;
        Base64Input.Focus();
    }

    private void Paste_Click(object sender, RoutedEventArgs e)
    {
        ToolActionHelper.Run(() =>
        {
            if (Clipboard.ContainsText())
            {
                Base64Input.Text = Clipboard.GetText();
            }
            else
            {
                Notifier.Info("The clipboard doesn't contain text.");
            }
        });
    }

    private void CopyOutput_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(Base64Output.Text, "Output");
    }
}
