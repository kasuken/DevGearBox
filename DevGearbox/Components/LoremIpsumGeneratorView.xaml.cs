using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DevGearbox.Services;

namespace DevGearbox.Components;

public partial class LoremIpsumGeneratorView : UserControl
{
    private const string DefaultStatus = "Pick a length and click Generate.";

    public LoremIpsumGeneratorView()
    {
        InitializeComponent();
    }

    private void LengthComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CustomPanel == null) return;
        // Show custom count input only when Custom is selected (index 4)
        CustomPanel.Visibility = LengthComboBox.SelectedIndex == 4
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void CustomCountText_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Generate();
            e.Handled = true;
        }
    }

    private void Generate_Click(object sender, RoutedEventArgs e) => Generate();

    private void Generate()
    {
        try
        {
            string generatedText;
            switch (LengthComboBox.SelectedIndex)
            {
                case 1:
                    generatedText = Utils.LoremIpsumGenerator.Generate(Utils.LoremIpsumGenerator.TextLength.Medium);
                    break;
                case 2:
                    generatedText = Utils.LoremIpsumGenerator.Generate(Utils.LoremIpsumGenerator.TextLength.Long);
                    break;
                case 3:
                    generatedText = Utils.LoremIpsumGenerator.Generate(Utils.LoremIpsumGenerator.TextLength.VeryLong);
                    break;
                case 4:
                    if (!int.TryParse(CustomCountText.Text, out var customCount) || customCount <= 0)
                    {
                        Notifier.Error("Enter a whole number of paragraphs greater than zero.", "Invalid paragraph count");
                        CustomCountText.Focus();
                        return;
                    }

                    generatedText = Utils.LoremIpsumGenerator.Generate(Utils.LoremIpsumGenerator.TextLength.Custom, customCount);
                    break;
                default:
                    generatedText = Utils.LoremIpsumGenerator.Generate(Utils.LoremIpsumGenerator.TextLength.Short);
                    break;
            }

            OutputText.Text = generatedText;
            StatusText.Text = Describe(generatedText);
        }
        catch (Exception ex)
        {
            Notifier.Error(ex.Message);
        }
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(OutputText.Text, "Text");
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        OutputText.Text = string.Empty;
        LengthComboBox.SelectedIndex = 0;
        CustomCountText.Text = "1";
        StatusText.Text = DefaultStatus;
    }

    /// <summary>Summarises the generated text, e.g. "3 paragraphs · 214 words · 1,402 characters".</summary>
    private static string Describe(string text)
    {
        var paragraphs = text.Split(new[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries).Length;
        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
        return $"{paragraphs} paragraph{(paragraphs == 1 ? "" : "s")} · {words:N0} words · {text.Length:N0} characters";
    }
}
