# 🛠️ DevGearbox

<p align="center"> <img src="https://img.shields.io/badge/Platform-Windows-blue" alt="Platform: Windows" /> <img src="https://img.shields.io/badge/Built%20With-WPF-lightgrey" alt="Built With: WPF" /> <img src="https://img.shields.io/badge/License-MIT-green" alt="License: MIT" /> <img src="https://img.shields.io/badge/Status-Beta-green" alt="Status: Beta" /> <img src="https://img.shields.io/badge/Offline-Yes-success" alt="Offline: Yes" /> <img src="https://img.shields.io/badge/Contributions-Welcome-brightgreen" alt="Contributions Welcome" /> </p>

**Your personal offline Swiss Army knife for developers**

All offline. No data leaves your machine.

<p align="center">
  <img src="docs/screenshots/json-formatter-light.png" alt="DevGearbox JSON formatter in light theme" width="900" />
</p>

<p align="center">
  <img src="docs/screenshots/jwt-debugger-dark.png" alt="DevGearbox JWT debugger in dark theme" width="445" />
  <img src="docs/screenshots/hash-generator-dark.png" alt="DevGearbox hash generator in dark theme" width="445" />
</p>

## ✨ Features

- 🧹 Format JSON, XML, and other data types
- 📊 Convert between JSON and CSV formats bidirectionally
- 🔢 Convert numbers between Binary, Octal, Decimal, and Hexadecimal with real-time updates
- ⏲️ Parse and understand CRON expressions with detailed breakdown
- 🔄 Convert between popular developer formats (e.g., Base64 ↔ String, Unix Timestamp ↔ DateTime)
- 🔍 Analyze authentication tokens like JWTs
- 🐛 Debug JWT tokens with split-panel view (header, payload, signature)
- 🎲 Generate GUIDs in all C# formats with one click
- 📝 Generate Lorem Ipsum placeholder text of different lengths using Bogus
- ✂️ Transform and manipulate text quickly (case conversions, URL encoding, etc.)
- 🔐 Generate cryptographic hashes (MD5, SHA-1, SHA-256, SHA-512)
- 🔎 Test and debug regular expressions with real-time feedback
- 🎨 Convert colors between HEX, RGB, HSL, HSB, HWB, and CMYK formats
- 📄 Detect file encodings with detailed analysis (UTF-8, UTF-16, ASCII, BOM detection)
- 🔒 All offline. No data leaves your machine
- ⚡ Lightweight and blazing fast
- 🧹 Clean temporary files and caches from Windows with customizable scan settings

## Detailed Features

### 🧼 Windows Cleaner
Scan and clean temporary files and caches from your Windows machine:
- **Smart Scanning:**
  - Windows Temp folders (user and system)
  - Prefetch files
  - Recycle Bin metadata
  - Browser caches (Chrome, Edge, Firefox)
    - Standard caches
    - Code caches
    - GPU caches
- **Customizable Settings:**
  - Toggle scan locations on/off via settings expander
  - Independently control Windows Temp, Prefetch, Recycle Bin, and Browser Caches
  - Safe defaults (Recycle Bin disabled by default)
- **Interactive Grid:**
  - **Sortable columns** - Click headers to sort by Category, Path, Size, or Status
  - **Multi-select** - Choose specific items to clean
  - **Select All/Deselect All** - Quick selection controls
  - **Real-time status** - Shows which files can be safely deleted
- **Smart Deletion:**
  - Only deletes files not in use or locked
  - Confirmation dialog before cleanup
  - Detailed summary after cleanup
- **Visual Feedback:**
  - **Prominent statistics** - Large, easy-to-read total files and size display
  - Selected items counter with file size
  - Progress indicators during scan and cleanup
  - Theme-aware summary bar
- **Safe & Secure:**
  - No system files touched
  - Only temporary and cache files
  - Clear error messages for locked files
  - All operations performed locally
- **Perfect for:**
  - Freeing up disk space
  - Regular system maintenance
  - Cleaning up after development work
  - Removing browser cache buildup

### 🔄 Encoders & Decoders
- **Base64 Encoder/Decoder**: Convert text to and from Base64 encoding
  - Encode any text to Base64
  - Decode Base64 strings back to plain text
  - Error handling for invalid Base64 input

### 🧹 Formatters
- **JSON Formatter**
  - Format (pretty-print) JSON with proper indentation
  - Minify JSON to remove all whitespace
  - Validation with clear error messages

- **XML Formatter**
  - Format (pretty-print) XML with proper indentation
  - Minify XML to remove all whitespace
  - Validation with clear error messages

### 📊 JSON ↔ CSV Converter
- **Bidirectional Conversion** - Convert in both directions
  - **JSON to CSV**: Convert JSON arrays to CSV format
    - Automatically extracts headers from JSON properties
    - Handles nested objects (flattened)
    - Proper CSV escaping (commas, quotes, newlines)
    - Alphabetically sorted columns
  - **CSV to JSON**: Convert CSV with headers to JSON array
    - First row used as property names
    - Automatic type detection (numbers, booleans, strings)
    - Pretty-printed JSON output
    - Handles quoted CSV values
  - **Split-panel interface** - Input on left, output on right
  - **Swap button** - Quickly reverse conversion
  - **Copy output** - One-click clipboard copy
  - **Clear error messages** - Helpful validation feedback

### 🔍 JWT Analyzer
- **JWT Token Analyzer**
  - Decode JWT tokens without validation
  - Display header information
  - Display payload/claims
  - Show token metadata (issuer, audience, expiration)
  - Check if token is expired
  - No network required - completely offline

### 🐛 JWT Debugger
- **JWT Token Debugger** - Split-panel debugging interface
  - **Left Panel:** Paste JWT token
  - **Right Panel:** See decoded parts
    - **Header:** Algorithm, token type, and metadata
    - **Payload:** Claims and user data
    - **Signature:** Base64Url encoded signature
  - Real-time decoding as you type
  - Copy individual sections to clipboard
  - Clear error messages for invalid tokens
  - Perfect for debugging authentication issues

### ⏰ Timestamp Converter
- **Unix Timestamp to DateTime**
  - Supports both seconds and milliseconds
  - Shows both UTC and local time
  - Automatic detection of timestamp format

- **DateTime to Unix Timestamp**
  - Interactive date and time picker
  - Returns both seconds and milliseconds
  - Easy-to-use interface

### ✂️ Text Transformer
Multiple text transformation tools:
- **UPPER CASE** - Convert text to uppercase
- **lower case** - Convert text to lowercase
- **PascalCase** - Convert to PascalCase (e.g., "hello world" → "HelloWorld")
- **camelCase** - Convert to camelCase (e.g., "hello world" → "helloWorld")
- **snake_case** - Convert to snake_case (e.g., "Hello World" → "hello_world")
- **kebab-case** - Convert to kebab-case (e.g., "Hello World" → "hello-world")
- **Reverse** - Reverse the text
- **Remove Whitespace** - Remove all whitespace characters
- **URL Encode** - Encode text for URLs
- **URL Decode** - Decode URL-encoded text

### 🔐 Hash Generator
Generate cryptographic hashes from text:
- **MD5** - Generate MD5 hash (not recommended for security)
- **SHA-1** - Generate SHA-1 hash (not recommended for security)
- **SHA-256** - Generate SHA-256 hash (secure)
- **SHA-512** - Generate SHA-512 hash (secure)
- One-click hash generation
- Lowercase hex output

### 🎨 Color Converter
Convert colors between multiple formats:
- **Color Picker** - RGB sliders with alpha channel control
- **HEX Input** - Enter HEX color codes directly (#RGB, #RRGGBB, #AARRGGBB)
- **Visual Preview** - See your color in real-time
- **Format Outputs:**
  - **HEX** - Standard hex format (#RRGGBB)
  - **HEX Alpha** - Hex with alpha channel (#AARRGGBB)
  - **RGB** - Red, Green, Blue (rgb(r, g, b))
  - **RGBA** - RGB with alpha (rgba(r, g, b, a))
  - **HSL** - Hue, Saturation, Lightness (hsl(h, s%, l%))
  - **HSLA** - HSL with alpha (hsla(h, s%, l%, a))
  - **HSB/HSV** - Hue, Saturation, Brightness (hsb(h, s%, b%))
  - **HWB** - Hue, Whiteness, Blackness (hwb(h, w%, b%))
  - **CMYK** - Cyan, Magenta, Yellow, Black (cmyk(c%, m%, y%, k%))
- **Quick Presets** - Common colors (red, green, blue, etc.)
- **Copy to Clipboard** - One-click copy for any format

### 🎲 GUID Generator
Generate GUIDs in all C# formats:
- **One-Click Generation** - Generate all formats with a single button click
- **All C# GUID Formats:**
  - **Format N** - 32 digits (no hyphens): `00000000000000000000000000000000`
  - **Format D** - Hyphens (default): `00000000-0000-0000-0000-000000000000`
  - **Format B** - Braces: `{00000000-0000-0000-0000-000000000000}`
  - **Format P** - Parentheses: `(00000000-0000-0000-0000-000000000000)`
  - **Format X** - Hexadecimal: `{0x00000000,0x0000,0x0000,{0x00,0x00,0x00,0x00,0x00,0x00,0x00,0x00}}`
  - **Base64** - Base64 encoded format
  - **Uppercase variants** - N and D in uppercase
- **Quick Copy Buttons** - Generate and copy specific format instantly
- **Copy All** - Copy all formats to clipboard at once
- **Format Labels** - Each GUID shows its format type name

### 📝 Lorem Ipsum Generator
Generate placeholder text using the Bogus library:
- **Predefined Lengths:**
  - **Short** - 1 paragraph
  - **Medium** - 3 paragraphs
  - **Long** - 5 paragraphs
  - **Very Long** - 10 paragraphs
  - **Custom** - Specify any number of paragraphs
- **Dropdown Selection** - Easy length selection from dropdown
- **Custom Count** - Enter custom paragraph count when "Custom" is selected
- **One-Click Generation** - Generate with a single button click
- **Copy to Clipboard** - Quick copy generated text
- **Clean Output** - Professional Lorem Ipsum text using Bogus library
- **Perfect for:**
  - Design mockups
  - Wireframes
  - Layout testing
  - Content placeholders

### 🔢 Number Base Converter
Real-time number base conversion:
- **4 Number Systems:**
  - **Base 2 (Binary)** - Binary representation (0s and 1s)
  - **Base 8 (Octal)** - Octal representation (0-7)
  - **Base 10 (Decimal)** - Standard decimal numbers
  - **Base 16 (Hexadecimal)** - Hex representation (0-9, A-F)
- **Real-Time Conversion** - Type in any field, others update automatically
- **Bidirectional** - Convert from any base to all others instantly
- **Error Handling** - Clear validation messages for invalid input
- **Large Numbers** - Supports up to 64-bit integers
- **Hex Prefix Support** - Accepts "0x" prefix for hexadecimal

### 🔗 URL Parser
Parse and analyze URLs with detailed breakdown:
- **Split-Panel Interface** - URL input on top, parsed results below
  - **Left Panel:** URL Components (scheme, host, port, path, query, fragment)
  - **Right Panel:** Query Parameters (key-value pairs)
- **Automatic Parsing** - Real-time parsing as you type
- **URL Components Extracted:**
  - **Scheme** - Protocol (http, https, ftp, etc.)
  - **Host** - Domain name or IP address
  - **Port** - Port number
  - **Path** - URL path
  - **Query String** - Full query string
  - **Fragment** - URL fragment/anchor
- **Query Parameter Extraction** - All parameters listed separately with keys and values
- **URL Decoding** - Automatically decodes URL-encoded characters
- **Copy Functions** - Copy components or parameters separately
- **Error Handling** - Clear messages for invalid URLs

### 🔎 Regex Tester
Test and debug regular expressions with real-time feedback:
- **Split-Panel Interface:**
  - **Top:** Regex pattern input
  - **Middle:** Test text input
  - **Bottom:** Match results and highlights
- **Real-Time Matching** - See results as you type
- **Match Highlighting** - Visual indication of matches in text
- **Match Details:**
  - Number of matches found
  - Match groups and captures
  - Match positions
- **Regex Options:**
  - Case-insensitive matching
  - Multiline mode
  - Single-line mode (dot matches newline)
- **Error Handling** - Clear validation for invalid patterns
- **Perfect for:**
  - Testing regex patterns before use in code
  - Debugging pattern matching issues
  - Learning regular expressions
  - Validating data extraction patterns

### ⏲️ Cron Parser
Parse and understand CRON expressions:
- **CRON Field Breakdown:**
  - **Minute** (0-59) - With explanation
  - **Hour** (0-23) - With explanation
  - **Day of Month** (1-31) - With explanation
  - **Month** (1-12) - With explanation
  - **Day of Week** (0-6, Sunday=0) - With explanation
- **Human-Readable Description** - Convert CRON to plain English
- **Next Run Times** - See upcoming scheduled executions (estimated)
- **Real-Time Parsing** - Auto-parse as you type
- **Example Buttons** - Quick examples (Daily, Every 15 min, Weekdays 9AM, Monthly)
- **Special Characters Support:**
  - `*` (asterisk) - Every value
  - `?` (question mark) - No specific value
  - `/` (slash) - Step values (e.g., */15 = every 15)
  - `-` (dash) - Ranges (e.g., 1-5 = Monday to Friday)
  - `,` (comma) - Multiple values (e.g., 1,3,5)

### 📄 File Encoding Detector
Analyze text file encodings with comprehensive detection:
- **Drag & Drop Interface** - Drop files directly for instant analysis
- **BOM Detection** - Identifies Byte Order Marks in files
  - UTF-8 BOM (EF BB BF)
  - UTF-16 LE/BE BOM (FF FE / FE FF)
  - UTF-32 LE/BE BOM (FF FE 00 00 / 00 00 FE FF)
- **Heuristic Analysis** - Detects encodings without BOM
  - ASCII (7-bit clean text)
  - UTF-8 (multi-byte validation)
  - UTF-16 LE/BE (null byte pattern analysis)
  - Windows-1252 (fallback for extended ASCII)
- **Detailed Results Panel:**
  - **Detected Encoding** - Clear encoding name
  - **File Size** - Human-readable format with byte count
  - **BOM Status** - ✓ Yes / ✗ No indicator
  - **Confidence Level** - Very High, High, or Low (Fallback)
  - **Analysis** - Plain-English explanation of detection method
- **Technical Details** (Expandable)
  - File metadata (path, size, last modified)
  - Codepage numbers for precise encoding selection
  - BOM byte sequences in hexadecimal
  - Recommendations and compatibility notes
- **Copy to Clipboard** - One-click copy of encoding name
- **Binary File Detection** - Identifies non-text files
- **Split-Panel Layout:**
  - Left: File selection and drag-drop zone
  - Right: Comprehensive detection results
- **Real-Time Analysis** - Instant encoding detection
- **Perfect for:**
  - Debugging encoding issues
  - Cross-platform file compatibility
  - Understanding legacy file formats
  - Determining correct encoding for import/export

### 🔍 Detection Methods
The File Encoding Detector uses three detection strategies:
1. **BOM Signatures** (Very High Confidence) - Most reliable, checks for Byte Order Marks
2. **Heuristic Analysis** (High Confidence) - Pattern-based detection for files without BOMs
3. **Fallback Detection** (Low Confidence) - Best-effort guess for ambiguous files

## 🔒 Privacy & Security

**All operations are performed locally. No data leaves your machine.**

- No internet connection required
- No telemetry or analytics
- No data collection
- No external API calls
- 100% offline functionality

## ⚡ Technical Details

- **Platform**: Windows WPF (.NET 10.0)
- **Language**: C#
- **Dependencies**:
  - WPF-UI 4 (Fluent controls and theming)
  - Newtonsoft.Json (for JSON parsing)
  - System.IdentityModel.Tokens.Jwt (for JWT decoding)
  - Bogus (for Lorem Ipsum generation)

## 🚀 Getting Started

### Prerequisites
- .NET 10.0 SDK or runtime
- Windows OS

### Building from Source
```bash
dotnet restore
dotnet build
dotnet test
```

### Running
```bash
dotnet run --project DevGearbox
```

Or simply run the executable from:
```
DevGearbox\bin\Debug\net10.0-windows\DevGearbox.exe
```

## 📝 Usage

1. Launch DevGearbox – tools are grouped by category in the sidebar
2. Press **Ctrl+K** and type to find a tool (e.g. `jwt`, `hash`, `cron`), then **Enter**
3. Paste your input, run the action, and copy the result – a toast confirms each copy

### ⌨️ Keyboard shortcuts

| Shortcut | Action |
|---|---|
| `Ctrl+K` / `Ctrl+Shift+F` | Focus tool search |
| `Enter` / `↓` (in search) | Open the first matching tool |
| `Esc` (in search) | Clear the search |

## 🎨 UI/UX

- Windows 11 Fluent design (WPF-UI) with Mica backdrop
- **Light, Dark and System themes** – switch from the sidebar footer
- Categorized sidebar with Fluent icons and instant search
- Consistent design system: shared typography, spacing and monospace code boxes (Cascadia Mono / Consolas)
- Non-blocking toast notifications
- Remembers your last tool and theme
## 📄 License

This project is open source and available for personal and commercial use.

## 🤝 Contributing

Contributions, issues, and feature requests are welcome!

## 🌟 Acknowledgments

Built with ❤️ for developers who value privacy and offline tools.

---

**Remember:** 🔒 All operations are performed locally. No data leaves your machine.

