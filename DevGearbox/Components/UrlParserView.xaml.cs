using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using DevGearbox.Services;
using Wpf.Ui.Controls;

namespace DevGearbox.Components;

public partial class UrlParserView : UserControl
{
    private const string EmptyStatus = "Enter a URL to parse";
    private Dictionary<string, string> _parameters = new();

    public UrlParserView()
    {
        InitializeComponent();
    }

    private void UrlInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        ParseUrl();
    }

    private void ParseButton_Click(object sender, RoutedEventArgs e)
    {
        ParseUrl();
    }

    private void ParseUrl()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(UrlInput.Text))
            {
                ClearOutputs();
                SetStatus(EmptyStatus, SymbolRegular.Info24, "TextFillColorSecondaryBrush");
                return;
            }

            var result = Utils.UrlParser.Parse(UrlInput.Text);
            if (!string.IsNullOrEmpty(result.Error))
            {
                ClearOutputs();
                SetStatus(result.Error, SymbolRegular.ErrorCircle24, "SystemFillColorCriticalBrush");
                return;
            }

            SchemeText.Text = result.Scheme;
            HostText.Text = result.Host;
            PortText.Text = result.Port;
            PathText.Text = result.Path;
            QueryText.Text = result.Query;

            if (!string.IsNullOrEmpty(result.Fragment))
            {
                FragmentText.Text = result.Fragment;
                FragmentBorder.Visibility = Visibility.Visible;
            }
            else
            {
                FragmentText.Text = "";
                FragmentBorder.Visibility = Visibility.Collapsed;
            }

            ParametersPanel.Children.Clear();
            _parameters = result.Parameters;
            if (result.Parameters.Count > 0)
            {
                foreach (var param in result.Parameters)
                {
                    CreateParameterControl(param.Key, param.Value);
                }
                NoParametersText.Visibility = Visibility.Collapsed;
                SetStatus($"Parsed URL with {result.Parameters.Count} parameter(s)", SymbolRegular.CheckmarkCircle24, "SystemFillColorSuccessBrush");
            }
            else
            {
                NoParametersText.Visibility = Visibility.Visible;
                SetStatus("Parsed URL (no parameters)", SymbolRegular.CheckmarkCircle24, "SystemFillColorSuccessBrush");
            }
        }
        catch (Exception ex)
        {
            ClearOutputs();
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

    private void CreateParameterControl(string key, string value)
    {
        var border = new Border
        {
            Style = (Style)FindResource("DG.Tile"),
            Margin = new Thickness(0, 0, 0, 8)
        };

        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var keyLabel = new System.Windows.Controls.TextBlock
        {
            Text = key,
            Style = (Style)FindResource("DG.Text.Label")
        };
        Grid.SetRow(keyLabel, 0);
        Grid.SetColumnSpan(keyLabel, 2);
        grid.Children.Add(keyLabel);

        var valueTextBox = new Wpf.Ui.Controls.TextBox
        {
            Text = value,
            Style = (Style)FindResource("DG.ValueBox"),
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 8, 0)
        };
        AutomationProperties.SetName(valueTextBox, $"{key} value");
        Grid.SetRow(valueTextBox, 1);
        grid.Children.Add(valueTextBox);

        var copyButton = new Wpf.Ui.Controls.Button
        {
            Appearance = ControlAppearance.Transparent,
            Icon = new SymbolIcon { Symbol = SymbolRegular.Copy24 },
            ToolTip = $"Copy {key} value",
            Padding = new Thickness(6),
            VerticalAlignment = VerticalAlignment.Center
        };
        AutomationProperties.SetName(copyButton, $"Copy {key} value");
        Grid.SetRow(copyButton, 1);
        Grid.SetColumn(copyButton, 1);
        copyButton.Click += (_, _) => Notifier.CopyToClipboard(value, $"'{key}' value");
        grid.Children.Add(copyButton);

        border.Child = grid;
        ParametersPanel.Children.Add(border);
    }

    private void ClearOutputs()
    {
        SchemeText.Text = "";
        HostText.Text = "";
        PortText.Text = "";
        PathText.Text = "";
        QueryText.Text = "";
        FragmentText.Text = "";
        FragmentBorder.Visibility = Visibility.Collapsed;
        ParametersPanel.Children.Clear();
        _parameters = new();
        NoParametersText.Visibility = Visibility.Collapsed;
    }

    private void Paste_Click(object sender, RoutedEventArgs e)
    {
        if (Clipboard.ContainsText())
        {
            UrlInput.Text = Clipboard.GetText().Trim();
        }
    }

    private void CopyParameters_Click(object sender, RoutedEventArgs e)
    {
        var text = string.Join(Environment.NewLine, _parameters.Select(p => $"{p.Key}={p.Value}"));
        Notifier.CopyToClipboard(text, "Parameters");
    }

    private void ClearAll_Click(object sender, RoutedEventArgs e)
    {
        UrlInput.Text = "";
        ClearOutputs();
        SetStatus(EmptyStatus, SymbolRegular.Info24, "TextFillColorSecondaryBrush");
    }
}
