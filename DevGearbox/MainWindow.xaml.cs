using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using DevGearbox.Models;
using DevGearbox.Services;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace DevGearbox;

public partial class MainWindow : FluentWindow
{
    private readonly IReadOnlyList<ToolItem> _tools;
    private readonly ICollectionView _toolsView;
    private readonly string? _initialToolId = AppSettings.Current.LastToolId;
    private string _query = string.Empty;

    public MainWindow()
    {
        InitializeComponent();

        var snackbar = new SnackbarService();
        snackbar.SetSnackbarPresenter(SnackbarPresenter);
        Notifier.Initialize(snackbar, message => StatusText.Text = message);

        _tools = ToolFactory.Instance.GetAllTools();
        _toolsView = new ListCollectionView(_tools.ToList());
        _toolsView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(ToolItem.Category)));
        _toolsView.Filter = item => item is ToolItem tool && tool.Matches(_query);
        NavList.ItemsSource = _toolsView;

        ToolCountText.Text = $"{_tools.Count} tools · v{GetVersion()}";
        VersionText.Text = $"v{GetVersion()}";

        InputBindings.Add(new KeyBinding(new RelayCommand(FocusSearch), Key.K, ModifierKeys.Control));
        InputBindings.Add(new KeyBinding(new RelayCommand(FocusSearch), Key.F, ModifierKeys.Control | ModifierKeys.Shift));

        Loaded += OnLoaded;
        Closing += (_, _) => AppSettings.Current.Save();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        AppThemeService.Apply(AppSettings.Current.Theme, this);
        UpdateThemeButton();

        var initial = _tools.FirstOrDefault(t => t.Id == _initialToolId) ?? _tools.FirstOrDefault();
        if (initial is null)
        {
            return;
        }

        _toolsView.MoveCurrentTo(initial);
        NavList.SelectedItem = initial;
        NavList.ScrollIntoView(initial);
    }

    private void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (NavList.SelectedItem is ToolItem tool)
        {
            NavigateToTool(tool);
        }
    }

    private void NavigateToTool(ToolItem tool)
    {
        ToolIcon.Symbol = tool.Symbol;
        ToolCategoryText.Text = tool.Category;
        ToolNameText.Text = tool.Name;
        ToolDescriptionText.Text = tool.Description;
        ToolContentControl.Content = tool.View;
        StatusText.Text = $"{tool.Name} — ready";

        AppSettings.Current.LastToolId = tool.Id;
    }

    private void FocusSearch()
    {
        SearchBox.Focus();
        SearchBox.SelectAll();
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        _query = SearchBox.Text ?? string.Empty;
        _toolsView.Refresh();

        var hasResults = !_toolsView.IsEmpty;
        EmptySearchState.Visibility = hasResults ? Visibility.Collapsed : Visibility.Visible;
        SearchShortcutHint.Visibility = string.IsNullOrEmpty(_query) ? Visibility.Visible : Visibility.Collapsed;
    }

    private void SearchBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Enter:
            case Key.Down:
                var first = _toolsView.Cast<ToolItem>().FirstOrDefault();
                if (first is null)
                {
                    return;
                }

                if (e.Key == Key.Enter || NavList.SelectedItem is not ToolItem selected || !_toolsView.Contains(selected))
                {
                    NavList.SelectedItem = first;
                }

                FocusSelectedNavItem();
                e.Handled = true;
                break;

            case Key.Escape:
                SearchBox.Text = string.Empty;
                e.Handled = true;
                break;
        }
    }

    private void FocusSelectedNavItem()
    {
        NavList.UpdateLayout();
        if (NavList.ItemContainerGenerator.ContainerFromItem(NavList.SelectedItem) is ListBoxItem container)
        {
            container.Focus();
        }
    }

    private void ThemeButton_Click(object sender, RoutedEventArgs e)
    {
        AppSettings.Current.Theme = AppThemeService.Next(AppSettings.Current.Theme);
        AppThemeService.Apply(AppSettings.Current.Theme, this);
        UpdateThemeButton();
        AppSettings.Current.Save();
    }

    private void UpdateThemeButton()
    {
        var theme = AppSettings.Current.Theme;
        ThemeButton.Content = theme.ToString();
        ThemeButton.Icon = new SymbolIcon(theme switch
        {
            AppThemePreference.Light => SymbolRegular.WeatherSunny24,
            AppThemePreference.Dark => SymbolRegular.WeatherMoon24,
            _ => SymbolRegular.DarkTheme24
        });
    }

    private static string GetVersion()
    {
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        return version is null ? "dev" : $"{version.Major}.{version.Minor}.{version.Build}";
    }

    private sealed class RelayCommand(Action execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => execute();
    }
}
