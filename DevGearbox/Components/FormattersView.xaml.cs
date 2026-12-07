using System;
using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;

namespace DevGearbox.Components;

public partial class FormattersView : UserControl
{
    public FormattersView()
    {
        InitializeComponent();
    }

    private void FormatJson_Click(object sender, RoutedEventArgs e) => RunJson(Utils.JsonFormatter.Format);

    private void MinifyJson_Click(object sender, RoutedEventArgs e) => RunJson(Utils.JsonFormatter.Minify);

    private void FormatXml_Click(object sender, RoutedEventArgs e) => RunXml(Utils.XmlFormatter.Format);

    private void MinifyXml_Click(object sender, RoutedEventArgs e) => RunXml(Utils.XmlFormatter.Minify);

    private void CopyJson_Click(object sender, RoutedEventArgs e) => Notifier.CopyToClipboard(JsonOutput.Text, "JSON");

    private void CopyXml_Click(object sender, RoutedEventArgs e) => Notifier.CopyToClipboard(XmlOutput.Text, "XML");

    private void SwapJson_Click(object sender, RoutedEventArgs e) => MoveOutputToInput(JsonOutput, JsonInput);

    private void SwapXml_Click(object sender, RoutedEventArgs e) => MoveOutputToInput(XmlOutput, XmlInput);

    private void ClearJson_Click(object sender, RoutedEventArgs e)
    {
        JsonInput.Clear();
        JsonOutput.Clear();
    }

    private void ClearXml_Click(object sender, RoutedEventArgs e)
    {
        XmlInput.Clear();
        XmlOutput.Clear();
    }

    private static void MoveOutputToInput(System.Windows.Controls.TextBox output, System.Windows.Controls.TextBox input)
    {
        if (string.IsNullOrEmpty(output.Text))
        {
            return;
        }

        input.Text = output.Text;
        output.Clear();
    }

    private void RunJson(Func<string, string> formatter)
    {
        if (!ToolActionHelper.RequireInput(JsonInput.Text, msg => Notifier.Info(msg), "Paste some JSON first."))
        {
            return;
        }

        ToolActionHelper.SetOutput(JsonOutput, () => formatter(JsonInput.Text));
    }

    private void RunXml(Func<string, string> formatter)
    {
        if (!ToolActionHelper.RequireInput(XmlInput.Text, msg => Notifier.Info(msg), "Paste some XML first."))
        {
            return;
        }

        ToolActionHelper.SetOutput(XmlOutput, () => formatter(XmlInput.Text));
    }
}
