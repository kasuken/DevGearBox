using System.Windows.Controls;
using Wpf.Ui.Controls;

namespace DevGearbox.Models;

public class ToolItem
{
    private readonly Func<UserControl> _viewFactory;
    private UserControl? _view;

    public ToolItem(string id, string name, SymbolRegular symbol, string category, string description, Func<UserControl> viewFactory, string keywords = "")
    {
        Id = id;
        Name = name;
        Symbol = symbol;
        Category = category;
        Description = description;
        Keywords = keywords;
        _viewFactory = viewFactory;
    }

    public string Id { get; }
    public string Name { get; }
    public SymbolRegular Symbol { get; }
    public string Category { get; }
    public string Description { get; }
    public string Keywords { get; }

    /// <summary>The view is created on first access so startup stays fast.</summary>
    public UserControl View => _view ??= _viewFactory();

    public bool Matches(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return true;
        }

        var q = query.Trim();
        return Name.Contains(q, StringComparison.OrdinalIgnoreCase)
            || Description.Contains(q, StringComparison.OrdinalIgnoreCase)
            || Category.Contains(q, StringComparison.OrdinalIgnoreCase)
            || Keywords.Contains(q, StringComparison.OrdinalIgnoreCase);
    }
}
