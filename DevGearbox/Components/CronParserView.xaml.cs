using System;
using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;
using Wpf.Ui.Controls;

namespace DevGearbox.Components;

public partial class CronParserView : UserControl
{
    private const string IdleStatus = "Enter a CRON expression to parse";

    public CronParserView()
    {
        InitializeComponent();
    }

    private void CronInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        ParseCron();
    }

    private void ParseButton_Click(object sender, RoutedEventArgs e)
    {
        ParseCron();
    }

    private void ParseCron()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(CronInput.Text))
            {
                ClearOutputs();
                SetStatus(IdleStatus, SymbolRegular.Info24, "TextFillColorSecondaryBrush");
                return;
            }

            var result = Utils.CronParser.Parse(CronInput.Text);
            if (!string.IsNullOrEmpty(result.Error))
            {
                ClearOutputs();
                SetStatus(result.Error, SymbolRegular.ErrorCircle24, "SystemFillColorCriticalBrush");
                return;
            }

            MinuteText.Text = result.Minute;
            MinuteExplain.Text = Utils.CronParser.ExplainField(result.Minute, "minute");
            HourText.Text = result.Hour;
            HourExplain.Text = Utils.CronParser.ExplainField(result.Hour, "hour");
            DayOfMonthText.Text = result.DayOfMonth;
            DayOfMonthExplain.Text = Utils.CronParser.ExplainField(result.DayOfMonth, "day");
            MonthText.Text = result.Month;
            MonthExplain.Text = Utils.CronParser.ExplainField(result.Month, "month");
            DayOfWeekText.Text = result.DayOfWeek;
            DayOfWeekExplain.Text = Utils.CronParser.ExplainField(result.DayOfWeek, "day of week");

            DescriptionText.Text = result.Description;

            NextRunsText.Text = result.NextRuns.Count > 0
                ? string.Join("\n", result.NextRuns)
                : "Unable to calculate next runs";

            SetStatus("CRON expression parsed successfully", SymbolRegular.CheckmarkCircle24, "SystemFillColorSuccessBrush");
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
        StatusIcon.Symbol = symbol;
        // Resource reference so the status color follows runtime theme changes.
        StatusIcon.SetResourceReference(IconElement.ForegroundProperty, brushKey);
    }

    private void ClearOutputs()
    {
        MinuteText.Text = "";
        MinuteExplain.Text = "";
        HourText.Text = "";
        HourExplain.Text = "";
        DayOfMonthText.Text = "";
        DayOfMonthExplain.Text = "";
        MonthText.Text = "";
        MonthExplain.Text = "";
        DayOfWeekText.Text = "";
        DayOfWeekExplain.Text = "";
        DescriptionText.Text = "";
        NextRunsText.Text = "";
    }

    private void ClearAll_Click(object sender, RoutedEventArgs e)
    {
        CronInput.Text = "";
        ClearOutputs();
        SetStatus(IdleStatus, SymbolRegular.Info24, "TextFillColorSecondaryBrush");
        CronInput.Focus();
    }

    private void CopyExpression_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(CronInput.Text.Trim(), "CRON expression");
    }

    private void CopyDescription_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(DescriptionText.Text, "Description");
    }

    private void CopyNextRuns_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(NextRunsText.Text, "Next run times");
    }

    private void UseExample1_Click(object sender, RoutedEventArgs e)
    {
        CronInput.Text = "0 0 * * *";
    }

    private void UseExample2_Click(object sender, RoutedEventArgs e)
    {
        CronInput.Text = "*/15 * * * *";
    }

    private void UseExample3_Click(object sender, RoutedEventArgs e)
    {
        CronInput.Text = "0 9 * * 1-5";
    }

    private void UseExample4_Click(object sender, RoutedEventArgs e)
    {
        CronInput.Text = "30 14 1 * *";
    }
}
