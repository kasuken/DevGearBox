using DevGearbox.Models;
using DevGearbox.Services;
using Wpf.Ui.Controls;

namespace DevGearbox.Tests;

public class ToolRegistryTests
{
    [Fact]
    public void GetAllTools_HasUniqueIdsAndValidMetadata()
    {
        var tools = ToolFactory.Instance.GetAllTools();

        Assert.NotEmpty(tools);
        Assert.Equal(tools.Count, tools.Select(t => t.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(tools, t =>
        {
            Assert.False(string.IsNullOrWhiteSpace(t.Name));
            Assert.False(string.IsNullOrWhiteSpace(t.Category));
            Assert.True(Enum.IsDefined(t.Symbol), $"Invalid icon for {t.Id}");
        });
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("  ", true)]
    [InlineData("base64", true)]   // name
    [InlineData("ENCODING", true)] // category, case-insensitive
    [InlineData("decode", true)]   // keywords
    [InlineData("toolbox", false)]
    public void Matches_SearchesNameCategoryDescriptionAndKeywords(string query, bool expected)
    {
        var tool = new ToolItem("b64", "Base64", SymbolRegular.Code24, "Encoding & Security",
            "Encode text", () => throw new InvalidOperationException(), "decode");

        Assert.Equal(expected, tool.Matches(query));
    }
}
