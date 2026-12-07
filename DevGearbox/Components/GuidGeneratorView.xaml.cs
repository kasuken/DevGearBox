using System;
using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;

namespace DevGearbox.Components;

/// <summary>
/// Interaction logic for GuidGeneratorView.xaml
/// </summary>
public partial class GuidGeneratorView : UserControl
{
    private const string EmptyHero = "—";

    private Guid _currentGuid;

    public GuidGeneratorView()
    {
        InitializeComponent();

        // Start with a value so the tool is useful the moment it opens.
        GenerateAllGuidFormats();
    }

    private void GenerateGuid_Click(object sender, RoutedEventArgs e)
    {
        GenerateAllGuidFormats();
        Notifier.Status("Generated a new GUID in all 9 formats.");
    }

    private void GenerateAllGuidFormats()
    {
        _currentGuid = Guid.NewGuid();

        HeroGuid.Text = _currentGuid.ToString("D");
        FormatN_Output.Text = _currentGuid.ToString("N");
        FormatD_Output.Text = _currentGuid.ToString("D");
        FormatB_Output.Text = _currentGuid.ToString("B");
        FormatP_Output.Text = _currentGuid.ToString("P");
        FormatX_Output.Text = _currentGuid.ToString("X");
        DefaultFormat_Output.Text = _currentGuid.ToString();
        Base64_Output.Text = Convert.ToBase64String(_currentGuid.ToByteArray());
        UpperN_Output.Text = _currentGuid.ToString("N").ToUpperInvariant();
        UpperD_Output.Text = _currentGuid.ToString("D").ToUpperInvariant();
    }

    private void CopyFormatN_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(FormatN_Output.Text, "Format N GUID");

    private void CopyFormatD_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(FormatD_Output.Text, "Format D GUID");

    private void CopyFormatB_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(FormatB_Output.Text, "Format B GUID");

    private void CopyFormatP_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(FormatP_Output.Text, "Format P GUID");

    private void CopyFormatX_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(FormatX_Output.Text, "Format X GUID");

    private void CopyDefault_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(DefaultFormat_Output.Text, "Default format GUID");

    private void CopyBase64_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(Base64_Output.Text, "Base64 GUID");

    private void CopyUpperN_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(UpperN_Output.Text, "Uppercase N GUID");

    private void CopyUpperD_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(UpperD_Output.Text, "Uppercase D GUID");

    private void ClearAll_Click(object sender, RoutedEventArgs e)
    {
        HeroGuid.Text = EmptyHero;
        FormatN_Output.Text = "";
        FormatD_Output.Text = "";
        FormatB_Output.Text = "";
        FormatP_Output.Text = "";
        FormatX_Output.Text = "";
        DefaultFormat_Output.Text = "";
        Base64_Output.Text = "";
        UpperN_Output.Text = "";
        UpperD_Output.Text = "";
        Notifier.Status("Cleared all GUID formats.");
    }
}
