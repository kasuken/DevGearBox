using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;

namespace DevGearbox.Components;

public partial class SqlFormatterView : UserControl
{
    public SqlFormatterView()
    {
        InitializeComponent();
    }

    private void Format_Click(object sender, RoutedEventArgs e)
    {
        if (!ToolActionHelper.RequireInput(SqlInput.Text, message => Notifier.Info(message), "Paste a SQL query first."))
        {
            return;
        }

        ToolActionHelper.SetOutput(SqlOutput, () => Utils.SqlFormatter.Format(SqlInput.Text));
    }

    private void Copy_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(SqlOutput.Text, "SQL");

    private void Swap_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(SqlOutput.Text))
        {
            return;
        }

        SqlInput.Text = SqlOutput.Text;
        SqlOutput.Clear();
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        SqlInput.Clear();
        SqlOutput.Clear();
    }
}
