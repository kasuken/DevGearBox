using System;
using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;

namespace DevGearbox.Components;

public partial class NumberBaseConverterView : UserControl
{
    private bool _isUpdating = false;
    
    public NumberBaseConverterView()
    {
        InitializeComponent();
    }
    
    private void BinaryInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        HandleInput(BinaryInput, "binary", () =>
        {
            OctalInput.Text = Utils.NumberBaseConverter.BinaryConverter.ToOctal(BinaryInput.Text);
            DecimalInput.Text = Utils.NumberBaseConverter.BinaryConverter.ToDecimal(BinaryInput.Text);
            HexInput.Text = Utils.NumberBaseConverter.BinaryConverter.ToHex(BinaryInput.Text);
        }, "Converted from Binary");
    }
    

    private void OctalInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        HandleInput(OctalInput, "octal", () =>
        {
            BinaryInput.Text = Utils.NumberBaseConverter.OctalConverter.ToBinary(OctalInput.Text);
            DecimalInput.Text = Utils.NumberBaseConverter.OctalConverter.ToDecimal(OctalInput.Text);
            HexInput.Text = Utils.NumberBaseConverter.OctalConverter.ToHex(OctalInput.Text);
        }, "Converted from Octal");
    }
    

    private void DecimalInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        HandleInput(DecimalInput, "decimal", () =>
        {
            BinaryInput.Text = Utils.NumberBaseConverter.DecimalConverter.ToBinary(DecimalInput.Text);
            OctalInput.Text = Utils.NumberBaseConverter.DecimalConverter.ToOctal(DecimalInput.Text);
            HexInput.Text = Utils.NumberBaseConverter.DecimalConverter.ToHex(DecimalInput.Text);
        }, "Converted from Decimal");
    }
    
    private void HexInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        HandleInput(HexInput, "hex", () =>
        {
            BinaryInput.Text = Utils.NumberBaseConverter.HexConverter.ToBinary(HexInput.Text);
            OctalInput.Text = Utils.NumberBaseConverter.HexConverter.ToOctal(HexInput.Text);
            DecimalInput.Text = Utils.NumberBaseConverter.HexConverter.ToDecimal(HexInput.Text);
        }, "Converted from Hexadecimal");
    }
    

    private void ClearAllExcept(string except)
    {
        if (except != "binary") BinaryInput.Text = "";
        if (except != "octal") OctalInput.Text = "";
        if (except != "decimal") DecimalInput.Text = "";
        if (except != "hex") HexInput.Text = "";
    }
    
    private void ClearAll_Click(object sender, RoutedEventArgs e)
    {
        _isUpdating = true;
        ClearAllExcept(string.Empty);
        ResetStatus();
        _isUpdating = false;
    }

    private void HandleInput(System.Windows.Controls.TextBox source, string exceptKey, Action conversion, string successMessage)
    {
        if (_isUpdating)
        {
            return;
        }

        try
        {
            _isUpdating = true;
            if (string.IsNullOrWhiteSpace(source.Text))
            {
                ClearAllExcept(exceptKey);
                ResetStatus();
                return;
            }

            conversion();
            UpdateStatus(successMessage, "DG.Text.Success");
        }
        catch (Exception ex)
        {
            UpdateStatus($"Error: {ex.Message}", "DG.Text.Error");
        }
        finally
        {
            _isUpdating = false;
        }
    }

    private void CopyValue_Click(object sender, RoutedEventArgs e)
    {
        var (value, what) = ((sender as FrameworkElement)?.Tag as string) switch
        {
            "Binary" => (BinaryInput.Text, "Binary value"),
            "Octal" => (OctalInput.Text, "Octal value"),
            "Decimal" => (DecimalInput.Text, "Decimal value"),
            "Hex" => (HexInput.Text, "Hex value"),
            _ => (string.Empty, "Value")
        };

        Notifier.CopyToClipboard(value, what);
    }

    private void ResetStatus()
    {
        UpdateStatus("Type a number in any field; the others update as you type.", "DG.Text.Body");
    }

    /// <summary>
    /// Shows inline status text. The style is applied as a resource reference so its
    /// theme brushes follow Light/Dark switches; the text itself states success or error.
    /// </summary>
    private void UpdateStatus(string message, string styleKey)
    {
        StatusText.Text = message;
        StatusText.SetResourceReference(StyleProperty, styleKey);
    }
}

