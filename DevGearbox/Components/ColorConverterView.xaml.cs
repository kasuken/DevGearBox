using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using DevGearbox.Services;

namespace DevGearbox.Components;

/// <summary>
/// Interaction logic for ColorConverterView.xaml
/// </summary>
public partial class ColorConverterView : UserControl
{
    private Color _currentColor = Colors.Black;

    // True while sliders are moved programmatically from a typed HEX value,
    // so the slider handlers don't rewrite the HEX box under the user's caret.
    private bool _syncingFromHex;

    public ColorConverterView()
    {
        InitializeComponent();
        UpdateColorOutputs(Colors.Black);
    }

    private void HexInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (HexInput == null)
            return;

        if (string.IsNullOrWhiteSpace(HexInput.Text))
        {
            SetHexError(false);
            return;
        }

        Color color;
        try
        {
            color = Utils.ColorFormatConverter.FromHex(HexInput.Text);
        }
        catch
        {
            // Partial or invalid HEX while typing: keep the last valid color and flag it.
            SetHexError(true);
            return;
        }

        SetHexError(false);
        _currentColor = color;
        SyncSliders(color);
        UpdateColorPreview(color);
        UpdateColorOutputs(color);
    }

    private void SetHexError(bool hasError)
    {
        if (HexError != null)
        {
            HexError.Visibility = hasError ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    private void RedSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdateFromRgb();
    }

    private void GreenSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdateFromRgb();
    }

    private void BlueSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdateFromRgb();
    }

    private void AlphaSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        UpdateFromRgb();
    }

    private void UpdateFromRgb()
    {
        if (_syncingFromHex)
            return;

        if (RedSlider == null || GreenSlider == null || BlueSlider == null || AlphaSlider == null || HexInput == null)
            return;

        byte r = (byte)RedSlider.Value;
        byte g = (byte)GreenSlider.Value;
        byte b = (byte)BlueSlider.Value;
        byte a = (byte)AlphaSlider.Value;

        var color = Color.FromArgb(a, r, g, b);
        _currentColor = color;

        SetHexText(color);
        UpdateColorPreview(color);
        UpdateColorOutputs(color);
    }

    private void SyncSliders(Color color)
    {
        if (RedSlider == null || GreenSlider == null || BlueSlider == null || AlphaSlider == null)
            return;

        _syncingFromHex = true;
        try
        {
            RedSlider.Value = color.R;
            GreenSlider.Value = color.G;
            BlueSlider.Value = color.B;
            AlphaSlider.Value = color.A;
        }
        finally
        {
            _syncingFromHex = false;
        }
    }

    private void SetHexText(Color color)
    {
        // Update hex input without triggering TextChanged
        HexInput.TextChanged -= HexInput_TextChanged;
        HexInput.Text = Utils.ColorFormatConverter.ToHex(color);
        HexInput.TextChanged += HexInput_TextChanged;
        SetHexError(false);
    }

    private void UpdateColorPreview(Color color)
    {
        if (ColorPreview != null)
        {
            // The preview shows user data, so a concrete brush is intended here.
            ColorPreview.Fill = new SolidColorBrush(color);
        }
    }

    private void UpdateColorOutputs(Color color)
    {
        if (HexOutput == null) return;

        HexOutput.Text = Utils.ColorFormatConverter.ToHex(color);
        HexAlphaOutput.Text = Utils.ColorFormatConverter.ToHexAlpha(color);
        RgbOutput.Text = Utils.ColorFormatConverter.ToRgb(color);
        RgbaOutput.Text = Utils.ColorFormatConverter.ToRgba(color);
        HslOutput.Text = Utils.ColorFormatConverter.ToHsl(color);
        HslaOutput.Text = Utils.ColorFormatConverter.ToHsla(color);
        HsbOutput.Text = Utils.ColorFormatConverter.ToHsb(color);
        HwbOutput.Text = Utils.ColorFormatConverter.ToHwb(color);
        CmykOutput.Text = Utils.ColorFormatConverter.ToCmyk(color);

        // Update RGB value labels
        RedValue.Text = color.R.ToString();
        GreenValue.Text = color.G.ToString();
        BlueValue.Text = color.B.ToString();
        AlphaValue.Text = color.A.ToString();
    }

    private void PresetColor_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string colorName)
        {
            Color color = colorName switch
            {
                "Red" => Colors.Red,
                "Green" => Colors.Green,
                "Blue" => Colors.Blue,
                "Yellow" => Colors.Yellow,
                "Cyan" => Colors.Cyan,
                "Magenta" => Colors.Magenta,
                "White" => Colors.White,
                "Black" => Colors.Black,
                "Gray" => Colors.Gray,
                "Orange" => Colors.Orange,
                "Purple" => Colors.Purple,
                "Pink" => Colors.Pink,
                _ => Colors.Black
            };

            SetColor(color);
        }
    }

    private void RandomColor_Click(object sender, RoutedEventArgs e)
    {
        var bytes = new byte[3];
        Random.Shared.NextBytes(bytes);
        SetColor(Color.FromArgb(255, bytes[0], bytes[1], bytes[2]));
    }

    private void SetColor(Color color)
    {
        _currentColor = color;

        // Move all sliders first, then refresh once, so intermediate slider values don't flash.
        SyncSliders(color);
        SetHexText(color);
        UpdateColorPreview(color);
        UpdateColorOutputs(color);
    }

    private void CopyToClipboard_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string format)
        {
            string value = format switch
            {
                "Hex" => HexOutput.Text,
                "HexAlpha" => HexAlphaOutput.Text,
                "RGB" => RgbOutput.Text,
                "RGBA" => RgbaOutput.Text,
                "HSL" => HslOutput.Text,
                "HSLA" => HslaOutput.Text,
                "HSB" => HsbOutput.Text,
                "HWB" => HwbOutput.Text,
                "CMYK" => CmykOutput.Text,
                _ => ""
            };

            var label = format == "HexAlpha" ? "HEX with alpha" : format.ToUpperInvariant();
            Notifier.CopyToClipboard(value, label);
        }
    }
}
