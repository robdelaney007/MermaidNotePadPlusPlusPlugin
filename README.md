# MermaidViewer

A Notepad++ plugin that renders [Mermaid](https://mermaid.js.org/) diagrams in a docked preview panel.

Open any file containing Mermaid syntax, press **Ctrl+Shift+M**, and see the rendered diagram on the right. The preview updates on every file save and tab switch.

## Features

- **Docked panel** -- renders to the right side of the editor via Notepad++'s docking manager
- **Save-to-refresh** -- diagram re-renders on Ctrl+S or when you switch tabs
- **Zoom** -- mouse wheel zooms in/out, centered on the cursor
- **Pan** -- click and drag to move around large diagrams
- **Reset** -- double-click to reset zoom/pan back to fit-to-view
- **Offline** -- mermaid.js v11 is bundled inside the DLL; no internet needed at runtime
- **Syntax errors** -- displayed inline in the panel instead of a blank screen

## How It Works

The plugin embeds `mermaid.min.js` (~2.75 MB) as a .NET resource. On first load it extracts the file to `%TEMP%\MermaidViewer\` and serves it to a [WebView2](https://developer.microsoft.com/en-us/microsoft-edge/webview2/) control via a virtual host mapping (`mermaid.local`). Diagram text is passed to the page via `ExecuteScriptAsync`, so the 2.75 MB library is loaded once and reused across refreshes.

## Requirements

- **Notepad++ 64-bit** (x64)
- **Microsoft Edge WebView2 Runtime** -- ships with Windows 10/11; if missing, download from [Microsoft](https://developer.microsoft.com/en-us/microsoft-edge/webview2/)

## Quick Install

Copy five DLLs from the build output into a `MermaidViewer` folder under the Notepad++ plugins directory and restart. See [INSTALL.md](INSTALL.md) for full instructions.

## Building from Source

Prerequisites:
- .NET Framework 4.8.1 Developer Pack
- MSBuild 15.0+ (Visual Studio 2017 Build Tools or later)

```
nuget restore MermaidViewer.sln
msbuild MermaidViewer.sln /p:Configuration=Release /p:Platform=x64
```

Output lands in `MermaidViewer\bin\Release\`. You need `MermaidViewer.dll`, the three `Microsoft.Web.WebView2.*.dll` files, and `WebView2Loader.dll`.

## Project Structure

```
MermaidViewer/
  Main.cs                    Plugin entry point (menu, notifications, toggle)
  MermaidPreviewPanel.cs     WebView2 form, HTML template, zoom/pan, rendering
  Resources/mermaid.min.js   Bundled mermaid v11 (embedded resource)
  PluginInfrastructure/      Notepad++ interop layer (from NppCSharpPluginPack)
```

## License

The `PluginInfrastructure/` files are from [NppCSharpPluginPack](https://github.com/molsonkiko/NppCSharpPluginPack) by Kasper B. Graversen et al. and are subject to their original license. The rest of the code in this repository is provided as-is.
