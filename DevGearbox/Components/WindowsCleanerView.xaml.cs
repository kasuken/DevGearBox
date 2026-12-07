using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using DevGearbox.Services;
using DevGearbox.Utils;

namespace DevGearbox.Components;

public partial class WindowsCleanerView : UserControl
{
    private List<CleanupItemViewModel> _items = new();
    private WindowsCleaner.CleanupResult? _lastScanResult;
    private GridViewColumnHeader? _lastHeaderClicked;
    private ListSortDirection _lastDirection = ListSortDirection.Ascending;

    public WindowsCleanerView()
    {
        InitializeComponent();
    }

    private async void ScanButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Disable buttons and show progress
            ScanButton.IsEnabled = false;
            CleanButton.IsEnabled = false;
            SelectAllButton.IsEnabled = false;
            DeselectAllButton.IsEnabled = false;
            ProgressBar.Visibility = Visibility.Visible;
            ProgressBar.IsIndeterminate = true;
            SetStatus("Scanning for temporary files and caches…", StatusKind.Neutral);
            EmptyStatePanel.Visibility = Visibility.Collapsed;

            // Clear previous results
            _items.Clear();
            ResultsListView.ItemsSource = null;

            // Build scan settings from UI
            var settings = new WindowsCleaner.ScanSettings
            {
                IncludeWindowsTemp = IncludeWindowsTempCheckBox.IsChecked == true,
                IncludePrefetch = IncludePrefetchCheckBox.IsChecked == true,
                IncludeRecycleBin = IncludeRecycleBinCheckBox.IsChecked == true,
                IncludeBrowserCaches = IncludeBrowserCachesCheckBox.IsChecked == true
            };

            // Perform scan in background
            var result = await Task.Run(() => WindowsCleaner.ScanForCleanup(settings));
            _lastScanResult = result;

            // Convert to view models
            _items = result.Items.Select(item => new CleanupItemViewModel
            {
                Path = item.Path,
                Size = item.Size,
                SizeFormatted = WindowsCleaner.FormatBytes(item.Size),
                Category = item.Category,
                CanDelete = item.CanDelete,
                StatusText = item.CanDelete ? "Ready" : item.ErrorMessage
            }).ToList();

            // Update UI
            ResultsListView.ItemsSource = _items;
            TotalFilesText.Text = result.TotalFiles.ToString();
            TotalSizeText.Text = WindowsCleaner.FormatBytes(result.TotalSize);
            
            // Show errors if any
            if (result.Errors.Any())
            {
                var errorSummary = $"Found {result.TotalFiles} items ({WindowsCleaner.FormatBytes(result.TotalSize)}). " +
                                 $"{result.Errors.Count} location(s) could not be scanned (may require admin).";
                SetStatus(errorSummary, StatusKind.Warning);
            }
            else
            {
                SetStatus($"Scan complete: found {result.TotalFiles} items ({WindowsCleaner.FormatBytes(result.TotalSize)}).", StatusKind.Success);
            }

            // Enable buttons
            SelectAllButton.IsEnabled = _items.Any();
            DeselectAllButton.IsEnabled = _items.Any();
            CleanButton.IsEnabled = false; // Enable only when items are selected

            // Show empty state if no items
            if (!_items.Any())
            {
                EmptyStateText.Text = "No temporary files found. Your system is clean!";
                EmptyStatePanel.Visibility = Visibility.Visible;
            }
        }
        catch (Exception ex)
        {
            SetStatus($"Error during scan: {ex.Message}", StatusKind.Error);
            EmptyStateText.Text = "The scan could not be completed. Try again.";
            EmptyStatePanel.Visibility = Visibility.Visible;
            Notifier.Error($"Error scanning for cleanup items: {ex.Message}", "Scan failed");
        }
        finally
        {
            ScanButton.IsEnabled = true;
            ProgressBar.IsIndeterminate = false;
            ProgressBar.Visibility = Visibility.Collapsed;
        }
    }

    private async void CleanButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedItems = ResultsListView.SelectedItems.Cast<CleanupItemViewModel>().ToList();
        
        if (!selectedItems.Any())
        {
            Notifier.Info("Select one or more items to clean.", "No selection");
            return;
        }

        // Confirm deletion
        var totalSize = WindowsCleaner.FormatBytes(selectedItems.Sum(i => i.Size));
        var message = $"Are you sure you want to delete {selectedItems.Count} item(s) ({totalSize})?\n\n" +
                     "This action cannot be undone.";
        
        var confirmResult = MessageBox.Show(message, "Confirm Cleanup", 
            MessageBoxButton.YesNo, MessageBoxImage.Warning);
        
        if (confirmResult != MessageBoxResult.Yes)
            return;

        try
        {
            // Disable buttons and show progress
            ScanButton.IsEnabled = false;
            CleanButton.IsEnabled = false;
            SelectAllButton.IsEnabled = false;
            DeselectAllButton.IsEnabled = false;
            ProgressBar.Visibility = Visibility.Visible;
            ProgressBar.IsIndeterminate = true;
            SetStatus("Cleaning up selected items…", StatusKind.Neutral);

            // Convert view models back to cleanup items
            var itemsToDelete = selectedItems.Select(vm => new WindowsCleaner.CleanupItem
            {
                Path = vm.Path,
                Size = vm.Size,
                Category = vm.Category,
                CanDelete = vm.CanDelete
            }).ToList();

            // Perform cleanup in background
            var result = await Task.Run(() => WindowsCleaner.PerformCleanup(itemsToDelete));

            // Remove deleted items from the list
            foreach (var item in selectedItems)
            {
                _items.Remove(item);
            }
            
            // Refresh the list view
            ResultsListView.ItemsSource = null;
            ResultsListView.ItemsSource = _items;

            // Update totals
            var remainingSize = _items.Sum(i => i.Size);
            TotalFilesText.Text = _items.Count.ToString();
            TotalSizeText.Text = WindowsCleaner.FormatBytes(remainingSize);
            SelectedText.Text = "0 items (0 B)";

            // Show summary
            var summary = $"Cleanup complete: deleted {result.DeletedFiles} items ({WindowsCleaner.FormatBytes(result.DeletedSize)}).";
            if (result.Errors.Any())
            {
                summary += $" {result.Errors.Count} item(s) could not be deleted (in use or locked).";
                SetStatus(summary, StatusKind.Warning);
                Notifier.Info(summary, "Cleanup finished with warnings");
            }
            else
            {
                SetStatus(summary, StatusKind.Success);
                Notifier.Success(summary, "Cleanup complete");
            }

            // Show empty state if no items remain
            if (!_items.Any())
            {
                EmptyStateText.Text = "All items cleaned! Your system is now cleaner.";
                EmptyStatePanel.Visibility = Visibility.Visible;
            }
        }
        catch (Exception ex)
        {
            SetStatus($"Error during cleanup: {ex.Message}", StatusKind.Error);
            Notifier.Error($"Error during cleanup: {ex.Message}", "Cleanup failed");
        }
        finally
        {
            ScanButton.IsEnabled = true;
            SelectAllButton.IsEnabled = _items.Any();
            DeselectAllButton.IsEnabled = _items.Any();
            ProgressBar.IsIndeterminate = false;
            ProgressBar.Visibility = Visibility.Collapsed;
        }
    }

    private enum StatusKind
    {
        Neutral,
        Success,
        Warning,
        Error
    }

    /// <summary>
    /// Updates the status line. Colors come from theme resources (via SetResourceReference)
    /// so they follow Light/Dark theme switches; the message text itself carries the meaning.
    /// </summary>
    private void SetStatus(string message, StatusKind kind)
    {
        StatusText.Text = message;
        var brushKey = kind switch
        {
            StatusKind.Success => "SystemFillColorSuccessBrush",
            StatusKind.Warning => "SystemFillColorCautionBrush",
            StatusKind.Error => "SystemFillColorCriticalBrush",
            _ => "TextFillColorSecondaryBrush"
        };
        StatusText.SetResourceReference(TextBlock.ForegroundProperty, brushKey);
    }

    private void SelectAllButton_Click(object sender, RoutedEventArgs e)
    {
        ResultsListView.SelectAll();
    }

    private void DeselectAllButton_Click(object sender, RoutedEventArgs e)
    {
        ResultsListView.SelectedItems.Clear();
    }

    private void ResultsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedItems = ResultsListView.SelectedItems.Cast<CleanupItemViewModel>().ToList();
        var selectedSize = selectedItems.Sum(i => i.Size);
        
        SelectedText.Text = $"{selectedItems.Count} items ({WindowsCleaner.FormatBytes(selectedSize)})";
        CleanButton.IsEnabled = selectedItems.Any();
    }

    private void GridViewColumnHeader_Click(object sender, RoutedEventArgs e)
    {
        var headerClicked = e.OriginalSource as GridViewColumnHeader;
        if (headerClicked == null || headerClicked.Role == GridViewColumnHeaderRole.Padding)
            return;

        ListSortDirection direction;

        if (headerClicked != _lastHeaderClicked)
        {
            direction = ListSortDirection.Ascending;
        }
        else
        {
            direction = _lastDirection == ListSortDirection.Ascending 
                ? ListSortDirection.Descending 
                : ListSortDirection.Ascending;
        }

        var columnBinding = headerClicked.Tag as string;
        if (string.IsNullOrEmpty(columnBinding))
            return;

        Sort(columnBinding, direction);

        // Update header visual indicator
        if (_lastHeaderClicked != null)
        {
            _lastHeaderClicked.Content = _lastHeaderClicked.Content.ToString()?.Replace(" ▲", "").Replace(" ▼", "");
        }

        headerClicked.Content = headerClicked.Content.ToString() + (direction == ListSortDirection.Ascending ? " ▲" : " ▼");

        _lastHeaderClicked = headerClicked;
        _lastDirection = direction;
    }

    private void Sort(string sortBy, ListSortDirection direction)
    {
        var dataView = CollectionViewSource.GetDefaultView(ResultsListView.ItemsSource);
        if (dataView == null)
            return;

        dataView.SortDescriptions.Clear();

        // For Size column, sort by the numeric Size property instead of formatted string
        if (sortBy == "Size")
        {
            dataView.SortDescriptions.Add(new SortDescription("Size", direction));
        }
        else
        {
            dataView.SortDescriptions.Add(new SortDescription(sortBy, direction));
        }

        dataView.Refresh();
    }
}

public class CleanupItemViewModel
{
    public string Path { get; set; } = string.Empty;
    public long Size { get; set; }
    public string SizeFormatted { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool CanDelete { get; set; }
    public string StatusText { get; set; } = string.Empty;
}
