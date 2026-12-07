# DevGearbox — AI Coding Agent Guide

This repository is a Windows WPF application targeting net10.0-windows. Agents should focus on the established patterns: thin UI `UserControl` views under Components, core logic under Utils, and a centralized tool registry via `ToolFactory` populating a categorized, searchable sidebar in the main window.

**Architecture**
- **App Type:** WPF desktop app — see [DevGearbox/DevGearbox.csproj](DevGearbox/DevGearbox.csproj) (`UseWPF` true, `TargetFramework` net10.0-windows).
- **UI Composition:** [DevGearbox/MainWindow.xaml](DevGearbox/MainWindow.xaml) is a WPF-UI `FluentWindow` with a grouped `ListBox` sidebar (by category, filterable via Ctrl+K search) and a content area that hosts the selected tool view.
- **Tool Registry:** Tools are declared in [DevGearbox/Services/ToolFactory.cs](DevGearbox/Services/ToolFactory.cs) as `ToolItem`s grouped by category (Encoding & Security, Format & Convert, Text & Parsing, Generators, System).
- **Data Model:** `ToolItem(id, name, SymbolRegular symbol, category, description, Func<UserControl> viewFactory, keywords)` — views are created lazily; see [DevGearbox/Models/ToolItem.cs](DevGearbox/Models/ToolItem.cs).
- **Styling:** All views use tokens/styles from [DevGearbox/Styles/DesignSystem.xaml](DevGearbox/Styles/DesignSystem.xaml) (DG.Panel, DG.CodeBox, DG.Text.Label, ...) and WPF-UI DynamicResource brushes. Never hardcode hex colors — the app supports Light/Dark/System themes (Services/AppThemeService.cs).
- **Feedback:** Use Services/Notifier (Success, Error, CopyToClipboard) for toasts instead of MessageBox; only destructive confirmations use a dialog.
- **Business Logic:** Per-tool logic lives in Utils (e.g., [DevGearbox/Utils/JsonFormatter.cs](DevGearbox/Utils/JsonFormatter.cs), [DevGearbox/Utils/JwtAnalyzer.cs](DevGearbox/Utils/JwtAnalyzer.cs)). Views call these methods from click handlers.

**Key Conventions**
- **Thin Views:** Keep `Components/*View.xaml.cs` minimal; delegate parsing/transformations to `Utils/*`.
- **Offline-Only:** No network calls, telemetry, or external APIs. All operations must remain local.
- **Error Messages:** Utils methods return friendly, human-readable errors (e.g., "Invalid JSON: …"). Follow this style.
- **Dependencies:** Use existing libraries already referenced in the csproj (Newtonsoft.Json, System.IdentityModel.Tokens.Jwt, Bogus). Avoid introducing new runtime dependencies unless necessary.

**Adding a New Tool (Pattern)**
- **1) Create UI:** Add a `UserControl` under [DevGearbox/Components](DevGearbox/Components) (e.g., `FooToolView.xaml` + `.xaml.cs`). Wire buttons to call Utils.
- **2) Implement Logic:** Add a focused static helper under [DevGearbox/Utils](DevGearbox/Utils) (e.g., `FooTool.cs`) with clear methods and error strings.
- **3) Register:** Add a new `ToolItem` in [DevGearbox/Services/ToolFactory.cs](DevGearbox/Services/ToolFactory.cs) with a unique `id`, `name`, a valid Fluent `SymbolRegular` icon, a category, description, view factory (`() => new FooToolView()`) and search keywords. Do not add a page title inside the view — the shell header shows it.
- **4) Test Manually:** Run the app and verify the new tool behaves (in both light and dark themes) like existing tools (clipboard, swap, toast patterns).

**Examples**
- **JSON ↔ CSV:** View uses Utils for conversions — see [DevGearbox/Components/JsonCsvConverterView.xaml.cs](DevGearbox/Components/JsonCsvConverterView.xaml.cs) calling [DevGearbox/Utils/JsonCsvConverter.cs](DevGearbox/Utils/JsonCsvConverter.cs).
- **JWT Tools:** [DevGearbox/Utils/JwtAnalyzer.cs](DevGearbox/Utils/JwtAnalyzer.cs) provides both analyze and debug flows; UI splits header/payload/signature.
- **Shell Population:** Startup loads tools via `ToolFactory.Instance.GetAllTools()` into a grouped `CollectionView` — see [DevGearbox/MainWindow.xaml.cs](DevGearbox/MainWindow.xaml.cs).

**Build & Run**
- **Prerequisites:** .NET SDK compatible with `net10.0-windows` on Windows.
- **CLI:**
	- `dotnet restore`
	- `dotnet build`
	- `dotnet run --project DevGearbox`
- **Script:** Quick build script at [build_script.ps1](build_script.ps1) performs clean/restore/build and outputs `build_result.txt`.
- **Executable:** Post-build output under `DevGearbox/bin/Debug/net10.0-windows/DevGearbox.exe`.

**Debugging Tips**
- Set `DevGearbox` as the startup project; use WPF event handlers in Components to exercise Utils methods.
- Keep logic in Utils unit-testable (static methods, pure transforms); views should catch exceptions and report them via `Notifier.Error`.

**Style & Safety**
- Nullable and implicit usings are enabled in the project.
- Preserve the offline-first design; do not introduce network or telemetry.
- Match existing status text and clipboard UX in Components (e.g., copy buttons, swap input/output).

If anything here is unclear or missing (e.g., specific tool behaviors or preferred error formats), tell me what to refine and I’ll update this guide.
