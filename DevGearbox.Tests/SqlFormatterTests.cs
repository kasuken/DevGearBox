using DevGearbox.Utils;

namespace DevGearbox.Tests;

public class SqlFormatterTests
{
    [Fact]
    public void Format_AddsClauseAndColumnLineBreaks()
    {
        const string sql = "select id,name from users where active=1 and role='admin'";

        var result = SqlFormatter.Format(sql);

        Assert.Equal("""
            SELECT
                id,
                name
            FROM users
            WHERE
                active = 1
                AND role = 'admin'
            """, result);
    }

    [Fact]
    public void Format_PreservesQuotedTextAndComments()
    {
        const string sql = "select 'hello, SELECT world' as greeting -- keep this\nfrom logs";

        var result = SqlFormatter.Format(sql);

        Assert.Contains("'hello, SELECT world' AS greeting", result);
        Assert.Contains("-- keep this\n", result);
        Assert.EndsWith("FROM logs", result);
    }

    [Fact]
    public void Format_EmptyInput_ReturnsEmptyString()
    {
        Assert.Empty(SqlFormatter.Format(" \t"));
    }
}
