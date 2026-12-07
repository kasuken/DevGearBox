using System;
using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;

namespace DevGearbox.Components;

public partial class TextTransformerView : UserControl
{
    public TextTransformerView()
    {
        InitializeComponent();
    }

    private void TextUpperCase_Click(object sender, RoutedEventArgs e)
    {
        ApplyTransform(Utils.TextTransformer.ToUpperCase);
    }

    private void TextLowerCase_Click(object sender, RoutedEventArgs e)
    {
        ApplyTransform(Utils.TextTransformer.ToLowerCase);
    }

    private void TextPascalCase_Click(object sender, RoutedEventArgs e)
    {
        ApplyTransform(Utils.TextTransformer.ToPascalCase);
    }

    private void TextCamelCase_Click(object sender, RoutedEventArgs e)
    {
        ApplyTransform(Utils.TextTransformer.ToCamelCase);
    }

    private void TextSnakeCase_Click(object sender, RoutedEventArgs e)
    {
        ApplyTransform(Utils.TextTransformer.ToSnakeCase);
    }

    private void TextKebabCase_Click(object sender, RoutedEventArgs e)
    {
        ApplyTransform(Utils.TextTransformer.ToKebabCase);
    }

    private void TextReverse_Click(object sender, RoutedEventArgs e)
    {
        ApplyTransform(Utils.TextTransformer.Reverse);
    }

    private void TextRemoveWhitespace_Click(object sender, RoutedEventArgs e)
    {
        ApplyTransform(Utils.TextTransformer.RemoveWhitespace);
    }

    private void TextUrlEncode_Click(object sender, RoutedEventArgs e)
    {
        ApplyTransform(Utils.TextTransformer.UrlEncode);
    }

    private void TextUrlDecode_Click(object sender, RoutedEventArgs e)
    {
        ApplyTransform(Utils.TextTransformer.UrlDecode);
    }

    private void Paste_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (Clipboard.ContainsText())
            {
                TextTransformInput.Text = Clipboard.GetText();
            }
            else
            {
                Notifier.Info("The clipboard doesn't contain text.");
            }
        }
        catch (Exception ex)
        {
            Notifier.Error($"Could not access the clipboard: {ex.Message}");
        }
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        TextTransformInput.Clear();
        TextOutput.Clear();
        TextTransformInput.Focus();
    }

    private void CopyOutput_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(TextOutput.Text, "Output");
    }

    private void UseOutputAsInput_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(TextOutput.Text))
        {
            Notifier.Info("Run a transformation first.");
            return;
        }

        TextTransformInput.Text = TextOutput.Text;
        TextOutput.Clear();
    }

    private void ApplyTransform(Func<string, string> transform)
    {
        ToolActionHelper.SetOutput(TextOutput, () => transform(TextTransformInput.Text));
    }
}
