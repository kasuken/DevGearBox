using DevGearbox.Components;
using DevGearbox.Models;
using Wpf.Ui.Controls;

namespace DevGearbox.Services;

public class ToolFactory
{
    public const string CategoryEncoding = "Encoding & Security";
    public const string CategoryConversion = "Format & Convert";
    public const string CategoryText = "Text & Parsing";
    public const string CategoryGenerators = "Generators";
    public const string CategorySystem = "System";

    private static ToolFactory? _instance;
    private IReadOnlyList<ToolItem>? _tools;

    public static ToolFactory Instance => _instance ??= new ToolFactory();

    private ToolFactory() { }

    public IReadOnlyList<ToolItem> GetAllTools() => _tools ??=
    [
        // Encoding & Security
        new("base64", "Base64", SymbolRegular.ArrowSwap24, CategoryEncoding,
            "Encode and decode Base64 strings", () => new Base64EncoderView(), "encode decode b64"),
        new("hash", "Hash Generator", SymbolRegular.Fingerprint24, CategoryEncoding,
            "MD5, SHA-1, SHA-256 and SHA-512 hashes", () => new HashGeneratorView(), "md5 sha checksum digest"),
        new("jwt-analyzer", "JWT Analyzer", SymbolRegular.Key24, CategoryEncoding,
            "Decode and analyze JWT tokens", () => new JwtAnalyzerView(), "token bearer oauth claims"),
        new("jwt-debugger", "JWT Debugger", SymbolRegular.Bug24, CategoryEncoding,
            "Inspect header, payload and signature of a JWT", () => new JwtDebuggerView(), "token signature claims"),

        // Format & Convert
        new("formatters", "JSON / XML Formatter", SymbolRegular.Braces24, CategoryConversion,
            "Pretty-print and minify JSON and XML", () => new FormattersView(), "beautify minify prettify"),
        new("sql-formatter", "SQL Formatter", SymbolRegular.DatabaseSearch24, CategoryConversion,
            "Format SQL queries for easier reading", () => new SqlFormatterView(), "sql query beautify prettify"),
        new("json-csv", "JSON ↔ CSV", SymbolRegular.Table24, CategoryConversion,
            "Convert between JSON and CSV", () => new JsonCsvConverterView(), "spreadsheet excel"),
        new("timestamp", "Timestamp", SymbolRegular.Clock24, CategoryConversion,
            "Convert Unix timestamps to dates and back", () => new TimestampConverterView(), "epoch unix date time"),
        new("number-base", "Number Base", SymbolRegular.Calculator24, CategoryConversion,
            "Binary, octal, decimal and hexadecimal", () => new NumberBaseConverterView(), "hex binary octal radix"),
        new("color", "Color Converter", SymbolRegular.Color24, CategoryConversion,
            "HEX, RGB, HSL, HSB, HWB and CMYK", () => new ColorConverterView(), "rgb hex hsl cmyk palette"),

        // Text & Parsing
        new("text", "Text Tools", SymbolRegular.TextCaseTitle24, CategoryText,
            "Change case, sort, trim and transform text", () => new TextTransformerView(), "upper lower camel snake case"),
        new("regex", "RegEx Tester", SymbolRegular.DocumentSearch24, CategoryText,
            "Test regular expressions and replacements", () => new RegexTesterView(), "regular expression match replace"),
        new("url", "URL Parser", SymbolRegular.Link24, CategoryText,
            "Break a URL into its components and query parameters", () => new UrlParserView(), "uri query string encode"),
        new("cron", "Cron Parser", SymbolRegular.CalendarClock24, CategoryText,
            "Explain CRON expressions in plain language", () => new CronParserView(), "schedule job crontab"),
        new("file-encoding", "File Encoding", SymbolRegular.DocumentData24, CategoryText,
            "Detect the encoding and BOM of any file", () => new FileEncodingDetectorView(), "utf8 utf16 bom charset"),

        // Generators
        new("guid", "GUID Generator", SymbolRegular.BracesVariable24, CategoryGenerators,
            "Generate GUIDs in every C# format", () => new GuidGeneratorView(), "uuid unique id"),
        new("lorem", "Lorem Ipsum", SymbolRegular.TextDescription24, CategoryGenerators,
            "Generate placeholder text", () => new LoremIpsumGeneratorView(), "placeholder dummy text"),

        // System
        new("cleaner", "Windows Cleaner", SymbolRegular.Broom24, CategorySystem,
            "Scan and clean temporary files and caches", () => new WindowsCleanerView(), "temp cache disk cleanup"),
    ];
}
