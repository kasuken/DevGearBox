using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using DevGearbox.Services;
using DevGearbox.Utils;
using Microsoft.Win32;
using Wpf.Ui.Controls;

namespace DevGearbox.Components;

public partial class FileEncodingDetectorView : UserControl
{
    private const string DefaultDropBorderBrushKey = "ControlStrokeColorDefaultBrush";
    private const string HoverDropBorderBrushKey = "AccentFillColorDefaultBrush";
    private const string IdleStatus = "Drop a file below or browse for one to begin";

    private string _lastDetectedEncoding = "";

    public FileEncodingDetectorView()
    {
        InitializeComponent();
    }

    private void DropArea_DragEnter(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
            SetDropHighlight(true);
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }

        e.Handled = true;
    }

    private void DropArea_DragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
            SetDropHighlight(true);
        }
        else
        {
            e.Effects = DragDropEffects.None;
            SetDropHighlight(false);
        }

        e.Handled = true;
    }

    private void DropArea_DragLeave(object sender, DragEventArgs e)
    {
        SetDropHighlight(false);
        e.Handled = true;
    }

    private void DropArea_Drop(object sender, DragEventArgs e)
    {
        SetDropHighlight(false);
        e.Handled = true;

        if (!e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            SetStatus("Please drop a valid file", InfoBarSeverity.Warning);
            return;
        }

        if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
        {
            ProcessFile(files[0]);
        }
    }

    private void SetDropHighlight(bool isActive)
    {
        // Resource references keep the highlight in sync with runtime theme changes.
        DropBorder.SetResourceReference(
            System.Windows.Controls.Border.BorderBrushProperty,
            isActive ? HoverDropBorderBrushKey : DefaultDropBorderBrushKey);
    }

    private void BrowseFile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            CheckFileExists = true,
            Multiselect = false,
            Title = "Select a file to analyze"
        };

        if (dialog.ShowDialog() == true)
        {
            ProcessFile(dialog.FileName);
        }
    }

    private void ProcessFile(string filePath)
    {
        try
        {
            SelectedFileText.Text = filePath;

            var fileInfo = new FileInfo(filePath);
            if (!fileInfo.Exists)
            {
                SetStatus("File not found", InfoBarSeverity.Error);
                ClearResults();
                return;
            }

            FileSizeText.Text = FormatFileSize(fileInfo.Length);

            var detailedResult = FileEncodingDetector.DetectEncodingDetailed(filePath);

            if (detailedResult.IsError)
            {
                DetectedEncodingText.Text = "Error";
                BomStatusText.Text = "—";
                ConfidenceText.Text = "—";
                AnalysisText.Text = detailedResult.EncodingName;
                TechnicalDetailsText.Text = "Unable to analyze file";
                SetStatus(detailedResult.EncodingName, InfoBarSeverity.Error);
                CopyEncodingButton.IsEnabled = false;
                CopyDetailsButton.IsEnabled = false;
                _lastDetectedEncoding = "";
            }
            else
            {
                DetectedEncodingText.Text = detailedResult.EncodingName;
                _lastDetectedEncoding = detailedResult.EncodingName;
                BomStatusText.Text = detailedResult.HasBOM ? "Yes" : "No";
                ConfidenceText.Text = detailedResult.Confidence;
                AnalysisText.Text = detailedResult.Analysis;
                TechnicalDetailsText.Text = BuildTechnicalDetails(detailedResult, fileInfo);

                SetStatus($"Detected: {detailedResult.EncodingName}", InfoBarSeverity.Success);

                CopyEncodingButton.IsEnabled = true;
                CopyDetailsButton.IsEnabled = true;
            }
        }
        catch (Exception ex)
        {
            SetStatus($"Error processing file: {ex.Message}", InfoBarSeverity.Error);
            ClearResults();
        }
    }

    private void CopyEncoding_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(_lastDetectedEncoding, "Encoding");
    }

    private void CopyDetails_Click(object sender, RoutedEventArgs e)
    {
        Notifier.CopyToClipboard(
            string.IsNullOrEmpty(_lastDetectedEncoding) ? null : TechnicalDetailsText.Text,
            "Technical details");
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        SelectedFileText.Text = "No file selected";
        ClearResults();
        SetStatus(IdleStatus, InfoBarSeverity.Informational);
    }

    private static string FormatFileSize(long bytes)
    {
        string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
        int suffixIndex = 0;
        double size = bytes;

        while (size >= 1024 && suffixIndex < suffixes.Length - 1)
        {
            size /= 1024;
            suffixIndex++;
        }

        return $"{size:N2} {suffixes[suffixIndex]} ({bytes:N0} bytes)";
    }

    private static string BuildTechnicalDetails(FileEncodingDetector.EncodingResult result, FileInfo fileInfo)
    {
        var details = $"File: {fileInfo.Name}\n";
        details += $"Path: {fileInfo.FullName}\n";
        details += $"Size: {fileInfo.Length:N0} bytes\n";
        details += $"Modified: {fileInfo.LastWriteTime:yyyy-MM-dd HH:mm:ss}\n";
        details += $"\nEncoding: {result.EncodingName}\n";
        details += $"BOM: {(result.HasBOM ? "Present" : "Not present")}\n";
        details += $"Confidence: {result.Confidence}\n";

        if (!string.IsNullOrEmpty(result.TechnicalNotes))
        {
            details += $"\nNotes:\n{result.TechnicalNotes}";
        }

        return details;
    }

    private void ClearResults()
    {
        DetectedEncodingText.Text = "—";
        FileSizeText.Text = "—";
        BomStatusText.Text = "—";
        ConfidenceText.Text = "—";
        AnalysisText.Text = "—";
        TechnicalDetailsText.Text = "No file analyzed yet";
        CopyEncodingButton.IsEnabled = false;
        CopyDetailsButton.IsEnabled = false;
        _lastDetectedEncoding = "";
    }

    private void SetStatus(string message, InfoBarSeverity severity)
    {
        StatusInfoBar.Title = message;
        StatusInfoBar.Severity = severity;
    }
}
