using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;

namespace DevGearbox.Components;

public partial class JwtAnalyzerView : UserControl
{
    public JwtAnalyzerView()
    {
        InitializeComponent();
    }

    private void AnalyzeJwt_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(JwtInput.Text))
        {
            Notifier.Info("Paste a JWT token to analyze.");
            return;
        }

        JwtOutput.Text = Utils.JwtAnalyzer.Analyze(JwtInput.Text);
    }

    private void Paste_Click(object sender, RoutedEventArgs e)
    {
        if (Clipboard.ContainsText())
        {
            JwtInput.Text = Clipboard.GetText().Trim();
        }
    }

    private void CopyOutput_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(JwtOutput.Text, "Analysis");

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        JwtInput.Text = "";
        JwtOutput.Text = "";
    }
}
