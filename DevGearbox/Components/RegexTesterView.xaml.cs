using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;

namespace DevGearbox.Components;

/// <summary>
/// Interaction logic for RegexTesterView.xaml
/// </summary>
public partial class RegexTesterView : UserControl
{
    // Patterns run on every keystroke, so cap evaluation time to keep the UI responsive
    // when a pattern backtracks catastrophically.
    private static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(1);

    public RegexTesterView()
    {
        InitializeComponent();
    }

    private void RegexInput_TextChanged(object sender, TextChangedEventArgs e) => TestRegex();

    private void TestInput_TextChanged(object sender, TextChangedEventArgs e) => TestRegex();

    private void Options_Changed(object sender, RoutedEventArgs e) => TestRegex();

    private void TestRegex_Click(object sender, RoutedEventArgs e) => TestRegex();

    private Regex CreateRegex(string pattern)
    {
        var options = RegexOptions.None;
        if (IgnoreCaseCheck.IsChecked == true)
        {
            options |= RegexOptions.IgnoreCase;
        }
        if (MultilineCheck.IsChecked == true)
        {
            options |= RegexOptions.Multiline;
        }
        return new Regex(pattern, options, MatchTimeout);
    }

    private void TestRegex()
    {
        // TextChanged/Checked can fire while InitializeComponent is still wiring up named elements.
        if (ResultOutput is null || MatchCount is null || IgnoreCaseCheck is null || MultilineCheck is null)
        {
            return;
        }

        try
        {
            var pattern = RegexInput.Text;
            var testText = TestInput.Text;

            if (string.IsNullOrEmpty(pattern))
            {
                ResultOutput.Text = "Enter a regular expression pattern to test.";
                SetMatchCount(0);
                return;
            }

            if (string.IsNullOrEmpty(testText))
            {
                ResultOutput.Text = "Enter test text to match against.";
                SetMatchCount(0);
                return;
            }

            var regex = CreateRegex(pattern);
            var matches = regex.Matches(testText);

            if (matches.Count == 0)
            {
                ResultOutput.Text = "No matches found.";
                SetMatchCount(0);
                return;
            }

            var output = new System.Text.StringBuilder();
            output.AppendLine($"Found {matches.Count} match(es):\n");

            for (int i = 0; i < matches.Count; i++)
            {
                var match = matches[i];
                output.AppendLine($"Match {i + 1}:");
                output.AppendLine($"  Value: \"{match.Value}\"");
                output.AppendLine($"  Index: {match.Index}");
                output.AppendLine($"  Length: {match.Length}");

                if (match.Groups.Count > 1)
                {
                    output.AppendLine("  Groups:");
                    for (int g = 1; g < match.Groups.Count; g++)
                    {
                        var group = match.Groups[g];
                        if (group.Success)
                        {
                            output.AppendLine($"    Group {regex.GroupNameFromNumber(g)}: \"{group.Value}\"");
                        }
                    }
                }

                output.AppendLine();
            }

            ResultOutput.Text = output.ToString();
            SetMatchCount(matches.Count);
        }
        catch (RegexMatchTimeoutException)
        {
            ResultOutput.Text = "Matching timed out. The pattern may cause excessive backtracking.";
            SetMatchCount(0);
        }
        catch (ArgumentException ex)
        {
            ResultOutput.Text = $"Invalid regular expression:\n{ex.Message}";
            SetMatchCount(0);
        }
    }

    private void SetMatchCount(int count)
    {
        MatchCount.Text = $"Matches: {count}";
    }

    private void ReplaceText_Click(object sender, RoutedEventArgs e)
    {
        var pattern = RegexInput.Text;
        var testText = TestInput.Text;

        if (string.IsNullOrEmpty(pattern))
        {
            Notifier.Info("Enter a regular expression pattern.");
            return;
        }

        if (string.IsNullOrEmpty(testText))
        {
            Notifier.Info("Enter test text.");
            return;
        }

        try
        {
            ReplaceOutput.Text = CreateRegex(pattern).Replace(testText, ReplacementInput.Text ?? string.Empty);
        }
        catch (RegexMatchTimeoutException)
        {
            ReplaceOutput.Text = "";
            Notifier.Error("Replacement timed out. The pattern may cause excessive backtracking.");
        }
        catch (ArgumentException ex)
        {
            ReplaceOutput.Text = "";
            Notifier.Error($"Invalid regular expression: {ex.Message}");
        }
    }

    private void CopyResults_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(ResultOutput.Text, "Match results");

    private void CopyReplace_Click(object sender, RoutedEventArgs e) =>
        Notifier.CopyToClipboard(ReplaceOutput.Text, "Replacement result");

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        RegexInput.Clear();
        TestInput.Clear();
        ReplacementInput.Clear();
        ReplaceOutput.Clear();
        TestRegex();
    }
}
