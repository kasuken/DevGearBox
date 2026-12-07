using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using DevGearbox.Services;

namespace DevGearbox.Components;

public partial class TimestampConverterView : UserControl
{
    private readonly DispatcherTimer _clockTimer = new() { Interval = TimeSpan.FromSeconds(1) };

    public TimestampConverterView()
    {
        InitializeComponent();
        DatePickerInput.SelectedDate = DateTime.Now;
        _clockTimer.Tick += (_, _) => UpdateCurrentTimestamp();
    }

    private void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateCurrentTimestamp();
        _clockTimer.Start();
    }

    private void UserControl_Unloaded(object sender, RoutedEventArgs e)
    {
        // Stop ticking while the view isn't shown; Loaded restarts it.
        _clockTimer.Stop();
    }

    private void UpdateCurrentTimestamp()
    {
        CurrentTimestampText.Text = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
    }

    private void UnixToDateTime_Click(object sender, RoutedEventArgs e)
    {
        ConvertUnixToDateTime();
    }

    private void UnixTimestampInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ConvertUnixToDateTime();
            e.Handled = true;
        }
    }

    private void UnixNow_Click(object sender, RoutedEventArgs e)
    {
        UnixTimestampInput.Text = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        ConvertUnixToDateTime();
    }

    private void ConvertUnixToDateTime()
    {
        ToolActionHelper.SetOutput(UnixToDateTimeOutput, () => Utils.TimestampConverter.UnixToDateTime(UnixTimestampInput.Text.Trim()));
    }

    private void DateTimeToUnix_Click(object sender, RoutedEventArgs e)
    {
        ConvertDateTimeToUnix();
    }

    private void TimeInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ConvertDateTimeToUnix();
            e.Handled = true;
        }
    }

    private void DateNow_Click(object sender, RoutedEventArgs e)
    {
        var now = DateTime.Now;
        DatePickerInput.SelectedDate = now.Date;
        TimeInput.Text = now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        ConvertDateTimeToUnix();
    }

    private void ConvertDateTimeToUnix()
    {
        ToolActionHelper.SetOutput(DateTimeToUnixOutput, () =>
        {
            if (!TryBuildDateTime(out var dateTime, out var error))
            {
                return error;
            }

            return Utils.TimestampConverter.DateTimeToUnix(dateTime);
        });
    }

    private void CopyCurrentTimestamp_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(CurrentTimestampText.Text, "Unix timestamp");
    }

    private void CopyUnixToDateTime_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(UnixToDateTimeOutput.Text, "Date");
    }

    private void CopyDateTimeToUnix_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(DateTimeToUnixOutput.Text, "Timestamp");
    }

    private bool TryBuildDateTime(out DateTime dateTime, out string error)
    {
        dateTime = DateTime.MinValue;
        error = string.Empty;

        if (!DatePickerInput.SelectedDate.HasValue)
        {
            error = "Please select a date";
            return false;
        }

        if (!TimeSpan.TryParse(TimeInput.Text, out var time))
        {
            error = "Invalid time format. Use HH:mm:ss";
            return false;
        }

        var date = DatePickerInput.SelectedDate.Value;
        dateTime = date.Date.Add(time);
        return true;
    }
}
