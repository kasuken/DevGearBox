using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;
using Wpf.Ui.Controls;

namespace DevGearbox.Components;

public partial class JsonCsvConverterView : UserControl
{
    private const string SampleJson = """
        [
          { "id": 1, "name": "Ada Lovelace", "email": "ada@example.com", "active": true },
          { "id": 2, "name": "Alan Turing", "email": "alan@example.com", "active": false },
          { "id": 3, "name": "Grace Hopper", "email": "grace@example.com", "active": true }
        ]
        """;

    public JsonCsvConverterView()
    {
        InitializeComponent();
    }

    private void JsonToCsv_Click(object sender, RoutedEventArgs e)
    {
        if (!ToolActionHelper.RequireInput(InputText.Text, message => ShowStatus(message, InfoBarSeverity.Warning), "Enter JSON data to convert."))
        {
            return;
        }

        ToolActionHelper.SetOutput(
            OutputText,
            () => Utils.JsonCsvConverter.JsonToCsv(InputText.Text),
            () => OnConverted("Converted JSON to CSV."),
            error => ShowStatus(error, InfoBarSeverity.Error));
    }

    private void CsvToJson_Click(object sender, RoutedEventArgs e)
    {
        if (!ToolActionHelper.RequireInput(InputText.Text, message => ShowStatus(message, InfoBarSeverity.Warning), "Enter CSV data to convert."))
        {
            return;
        }

        ToolActionHelper.SetOutput(
            OutputText,
            () => Utils.JsonCsvConverter.CsvToJson(InputText.Text, prettyPrint: true),
            () => OnConverted("Converted CSV to JSON."),
            error => ShowStatus(error, InfoBarSeverity.Error));
    }

    private void CopyOutput_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(OutputText.Text, "Output");
    }

    private void LoadSample_Click(object sender, RoutedEventArgs e)
    {
        InputText.Text = SampleJson;
        OutputText.Text = string.Empty;
        HideStatus();
    }

    private void ClearAll_Click(object sender, RoutedEventArgs e)
    {
        InputText.Text = string.Empty;
        OutputText.Text = string.Empty;
        HideStatus();
        InputText.Focus();
    }

    private void SwapInputOutput_Click(object sender, RoutedEventArgs e)
    {
        (InputText.Text, OutputText.Text) = (OutputText.Text, InputText.Text);
        HideStatus();
    }

    private void OnConverted(string message)
    {
        HideStatus();
        Notifier.Success(message, "Converted");
    }

    private void ShowStatus(string title, InfoBarSeverity severity)
    {
        StatusInfoBar.Title = title;
        StatusInfoBar.Severity = severity;
        StatusInfoBar.IsOpen = true;
    }

    private void HideStatus()
    {
        StatusInfoBar.IsOpen = false;
    }
}
