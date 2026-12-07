using System.Text;

namespace DevGearbox.Utils;

public static class SqlFormatter
{
    private static readonly HashSet<string> Clauses =
    [
        "SELECT", "FROM", "WHERE", "GROUP", "ORDER", "HAVING", "LIMIT", "OFFSET",
        "UNION", "EXCEPT", "INTERSECT", "JOIN", "LEFT", "RIGHT", "FULL", "CROSS",
        "INNER", "OUTER", "ON", "SET", "VALUES", "RETURNING"
    ];

    private static readonly HashSet<string> BooleanClauses = ["AND", "OR"];

    public static string Format(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql))
        {
            return string.Empty;
        }

        var tokens = Tokenize(sql);
        var output = new StringBuilder();
        var indent = 0;
        var parenthesisDepth = 0;
        var lineStart = true;

        for (var index = 0; index < tokens.Count; index++)
        {
            var token = tokens[index];
            var upper = token.ToUpperInvariant();

            if (token == "(")
            {
                AppendToken(output, token, ref lineStart, space: output.Length > 0 &&
                    char.IsLetterOrDigit(output[^1]) && tokens[Math.Max(0, index - 1)] is "IN" or "EXISTS");
                parenthesisDepth++;
                continue;
            }

            if (token == ")")
            {
                TrimTrailingWhitespace(output);
                output.Append(token);
                parenthesisDepth = Math.Max(0, parenthesisDepth - 1);
                lineStart = false;
                continue;
            }

            if (token == ",")
            {
                TrimTrailingWhitespace(output);
                output.Append(',');
                if (parenthesisDepth == 0)
                {
                    output.Append('\n');
                    AppendIndent(output, indent);
                    lineStart = true;
                }
                continue;
            }

            if (token == ";")
            {
                TrimTrailingWhitespace(output);
                output.Append(';');
                AppendNewLine(output);
                lineStart = true;
                continue;
            }

            if (parenthesisDepth == 0 && (Clauses.Contains(upper) || BooleanClauses.Contains(upper)))
            {
                var continuesJoin = upper == "JOIN" && index > 0 &&
                    tokens[index - 1].ToUpperInvariant() is "LEFT" or "RIGHT" or "FULL" or
                        "INNER" or "CROSS" or "OUTER";
                if (!continuesJoin)
                {
                    AppendNewLine(output);
                    AppendIndent(output, BooleanClauses.Contains(upper) ? indent : 0);
                }
                else
                {
                    output.Append(' ');
                }

                output.Append(upper);
                lineStart = false;

                if (!BooleanClauses.Contains(upper))
                {
                    indent = upper is "SELECT" or "WHERE" or "HAVING" or "SET" or "VALUES" ? 1 : 0;
                }

                if (upper == "SELECT" || upper == "WHERE" || upper == "HAVING" || upper == "SET" || upper == "VALUES")
                {
                    output.Append('\n');
                    AppendIndent(output, indent);
                    lineStart = true;
                }

                continue;
            }

            if (token.StartsWith("--", StringComparison.Ordinal))
            {
                AppendToken(output, token, ref lineStart);
                output.Append('\n');
                lineStart = true;
                continue;
            }

            if (token.StartsWith("/*", StringComparison.Ordinal))
            {
                AppendToken(output, token, ref lineStart);
                continue;
            }

            AppendToken(output, IsKeyword(upper) ? upper : token, ref lineStart,
                space: NeedsLeadingSpace(token, output, lineStart));
        }

        return output.ToString().TrimEnd();
    }

    private static void AppendToken(StringBuilder output, string token, ref bool lineStart, bool space = true)
    {
        if (lineStart)
        {
            lineStart = false;
            space = false;
        }

        if (space && output.Length > 0 && !char.IsWhiteSpace(output[^1]))
        {
            output.Append(' ');
        }

        output.Append(token);
    }

    private static bool NeedsLeadingSpace(string token, StringBuilder output, bool lineStart)
    {
        if (lineStart || output.Length == 0)
        {
            return false;
        }

        return token != "." && output[^1] != '.' && output[^1] != '(';
    }

    private static bool IsKeyword(string word) => Clauses.Contains(word) ||
        BooleanClauses.Contains(word) ||
        word is "AS" or "BY" or "ASC" or "DESC" or "DISTINCT" or "IN" or "IS" or "NOT" or
            "NULL" or "LIKE" or "BETWEEN" or "EXISTS" or "INTO" or "UPDATE" or "DELETE" or
            "INSERT" or "CREATE" or "ALTER" or "DROP" or "TABLE" or "VIEW" or "WITH" or
            "CASE" or "WHEN" or "THEN" or "ELSE" or "END";

    private static void AppendNewLine(StringBuilder output)
    {
        if (output.Length == 0)
        {
            return;
        }

        TrimTrailingWhitespace(output);
        if (output[^1] != '\n')
        {
            output.Append('\n');
        }
    }

    private static void AppendIndent(StringBuilder output, int indent) =>
        output.Append(' ', indent * 4);

    private static void TrimTrailingWhitespace(StringBuilder output)
    {
        while (output.Length > 0 && char.IsWhiteSpace(output[^1]))
        {
            output.Length--;
        }
    }

    private static List<string> Tokenize(string sql)
    {
        var tokens = new List<string>();

        for (var index = 0; index < sql.Length;)
        {
            if (char.IsWhiteSpace(sql[index]))
            {
                index++;
                continue;
            }

            if (sql[index] == '\'' || sql[index] == '"' || sql[index] == '`')
            {
                tokens.Add(ReadQuoted(sql, ref index));
                continue;
            }

            if (sql[index] == '[')
            {
                tokens.Add(ReadBracketed(sql, ref index));
                continue;
            }

            if (index + 1 < sql.Length && sql[index] == '-' && sql[index + 1] == '-')
            {
                var end = sql.IndexOf('\n', index);
                if (end < 0)
                {
                    end = sql.Length;
                }

                tokens.Add(sql[index..end].TrimEnd('\r'));
                index = end;
                continue;
            }

            if (index + 1 < sql.Length && sql[index] == '/' && sql[index + 1] == '*')
            {
                var end = sql.IndexOf("*/", index + 2, StringComparison.Ordinal);
                end = end < 0 ? sql.Length : end + 2;
                tokens.Add(sql[index..end]);
                index = end;
                continue;
            }

            if (char.IsLetterOrDigit(sql[index]) || sql[index] is '_' or '@' or '$' or '#')
            {
                var start = index++;
                while (index < sql.Length &&
                       (char.IsLetterOrDigit(sql[index]) || sql[index] is '_' or '@' or '$' or '#'))
                {
                    index++;
                }

                tokens.Add(sql[start..index]);
                continue;
            }

            var startIndex = index++;
            if (index < sql.Length && IsOperatorPair(sql[startIndex], sql[index]))
            {
                index++;
            }

            tokens.Add(sql[startIndex..index]);
        }

        return tokens;
    }

    private static string ReadQuoted(string sql, ref int index)
    {
        var quote = sql[index];
        var start = index++;

        while (index < sql.Length)
        {
            if (sql[index] == quote)
            {
                index++;
                if (index < sql.Length && sql[index] == quote)
                {
                    index++;
                    continue;
                }

                break;
            }

            index++;
        }

        return sql[start..index];
    }

    private static string ReadBracketed(string sql, ref int index)
    {
        var start = index++;
        while (index < sql.Length)
        {
            if (sql[index++] == ']' &&
                (index >= sql.Length || sql[index] != ']'))
            {
                break;
            }
        }

        return sql[start..index];
    }

    private static bool IsOperatorPair(char first, char second) =>
        (first, second) is ('<', '=') or ('>', '=') or ('<', '>') or ('!', '=') or (':', '=')
            or ('|', '|') or ('&', '&') or ('+', '=') or ('-', '=') or ('*', '=') or ('/', '=');
}
