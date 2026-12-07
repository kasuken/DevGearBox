using System;
using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;
using Wpf.Ui.Controls;

namespace DevGearbox.Components;

/// <summary>
/// Interaction logic for JwtDebuggerView.xaml
/// </summary>
public partial class JwtDebuggerView : UserControl
{
    public JwtDebuggerView()
    {
        InitializeComponent();
    }

    private void JwtTokenInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        DecodeJwtToken();
    }

    private void DecodeButton_Click(object sender, RoutedEventArgs e)
    {
        DecodeJwtToken();
    }

    private void DecodeJwtToken()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(JwtTokenInput.Text))
            {
                ClearOutputs();
                return;
            }

            var result = Utils.JwtAnalyzer.DebugJwt(JwtTokenInput.Text);

            HeaderOutput.Text = result.Header;
            PayloadOutput.Text = result.Payload;
            SignatureOutput.Text = result.Signature;

            if (!string.IsNullOrEmpty(result.Error))
            {
                SetStatus($"Error: {result.Error}", SymbolRegular.ErrorCircle24, "SystemFillColorCriticalBrush");
            }
            else
            {
                SetStatus("JWT token decoded successfully", SymbolRegular.CheckmarkCircle24, "SystemFillColorSuccessBrush");
            }
        }
        catch (Exception ex)
        {
            HeaderOutput.Text = "";
            PayloadOutput.Text = "";
            SignatureOutput.Text = "";
            SetStatus($"Error: {ex.Message}", SymbolRegular.ErrorCircle24, "SystemFillColorCriticalBrush");
        }
    }

    private void SetStatus(string message, SymbolRegular symbol, string brushKey)
    {
        StatusText.Text = message;
        StatusText.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, brushKey);
        StatusIcon.Symbol = symbol;
        StatusIcon.SetResourceReference(IconElement.ForegroundProperty, brushKey);
    }

    private void ClearOutputs()
    {
        HeaderOutput.Text = "";
        PayloadOutput.Text = "";
        SignatureOutput.Text = "";
        SetStatus("Enter a JWT token to decode", SymbolRegular.Info24, "TextFillColorSecondaryBrush");
    }

    private void CopyHeader_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(HeaderOutput.Text, "Header");

    private void CopyPayload_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(PayloadOutput.Text, "Payload");

    private void CopySignature_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(SignatureOutput.Text, "Signature");

    private void Paste_Click(object sender, RoutedEventArgs e)
    {
        if (Clipboard.ContainsText())
        {
            JwtTokenInput.Text = Clipboard.GetText().Trim();
        }
    }

    private void ClearAll_Click(object sender, RoutedEventArgs e)
    {
        JwtTokenInput.Text = "";
        ClearOutputs();
    }
}
