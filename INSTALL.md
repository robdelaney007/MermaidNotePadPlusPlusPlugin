# Installing MermaidViewer into Notepad++

## Prerequisites

- **Notepad++ 64-bit** (x64). Check via **? > About Notepad++** -- it should say "64-bit".
- **Microsoft Edge WebView2 Runtime**. Already present on most Windows 10/11 systems. If the plugin panel shows "WebView2 runtime not available", download the Evergreen Runtime from [https://developer.microsoft.com/en-us/microsoft-edge/webview2/](https://developer.microsoft.com/en-us/microsoft-edge/webview2/).

## Install from a Release Build

You need five files from the build output (`MermaidViewer\bin\Release\`):

| File | Purpose |
|---|---|
| `MermaidViewer.dll` | The plugin itself (~3 MB, includes bundled mermaid.js) |
| `Microsoft.Web.WebView2.Core.dll` | WebView2 managed core library |
| `Microsoft.Web.WebView2.WinForms.dll` | WebView2 WinForms control |
| `Microsoft.Web.WebView2.Wpf.dll` | WebView2 WPF dependency |
| `WebView2Loader.dll` | WebView2 native loader |

### Steps

1. **Close Notepad++** if it is running.

2. **Create the plugin folder.** Notepad++ expects each plugin in its own subfolder under the plugins directory. Open an **elevated** (Run as Administrator) Command Prompt or PowerShell and run:

   ```
   mkdir "%ProgramFiles%\Notepad++\plugins\MermaidViewer"
   ```

   > If you installed Notepad++ to a custom location, adjust the path accordingly.

3. **Copy the files** into that folder:

   ```
   copy MermaidViewer\bin\Release\MermaidViewer.dll "%ProgramFiles%\Notepad++\plugins\MermaidViewer\"
   copy MermaidViewer\bin\Release\Microsoft.Web.WebView2.Core.dll "%ProgramFiles%\Notepad++\plugins\MermaidViewer\"
   copy MermaidViewer\bin\Release\Microsoft.Web.WebView2.WinForms.dll "%ProgramFiles%\Notepad++\plugins\MermaidViewer\"
   copy MermaidViewer\bin\Release\Microsoft.Web.WebView2.Wpf.dll "%ProgramFiles%\Notepad++\plugins\MermaidViewer\"
   copy MermaidViewer\bin\Release\WebView2Loader.dll "%ProgramFiles%\Notepad++\plugins\MermaidViewer\"
   ```

4. **Start Notepad++.** You should see **Plugins > MermaidViewer > Toggle Mermaid Preview** in the menu bar.

### Portable Notepad++ Installs

If you use the portable (zip) edition, the plugins directory is next to `notepad++.exe`:

```
<notepad++ folder>\plugins\MermaidViewer\MermaidViewer.dll
<notepad++ folder>\plugins\MermaidViewer\Microsoft.Web.WebView2.Core.dll
<notepad++ folder>\plugins\MermaidViewer\Microsoft.Web.WebView2.WinForms.dll
<notepad++ folder>\plugins\MermaidViewer\Microsoft.Web.WebView2.Wpf.dll
<notepad++ folder>\plugins\MermaidViewer\WebView2Loader.dll
```

No elevation needed since the folder is user-writable.

## Verify It Works

1. Open or create a file with some Mermaid syntax, for example:

   ```
   graph LR
       A[Start] --> B{Decision}
       B -->|Yes| C[OK]
       B -->|No| D[Retry]
   ```

2. Press **Ctrl+Shift+M** (or use **Plugins > MermaidViewer > Toggle Mermaid Preview**).

3. A panel should dock to the right showing the rendered diagram.

4. Edit the text and press **Ctrl+S** -- the diagram updates.

5. Open another file and switch tabs -- the diagram updates to the new file's content.

## Usage Tips

| Action | Effect |
|---|---|
| **Ctrl+Shift+M** | Toggle the preview panel on/off |
| **Ctrl+S** | Save file and refresh the diagram |
| **Switch tabs** | Diagram updates to the active file |
| **Mouse wheel** | Zoom in/out (centered on cursor) |
| **Click + drag** | Pan around the diagram |
| **Double-click** | Reset zoom and pan to fit the view |

## Uninstall

1. Close Notepad++.
2. Delete the folder `%ProgramFiles%\Notepad++\plugins\MermaidViewer\`.
3. Optionally delete the temp directory `%TEMP%\MermaidViewer\` (contains the extracted `mermaid.min.js` and WebView2 cache).

## Troubleshooting

**Plugin doesn't appear in the menu**
- Confirm you're running 64-bit Notepad++. This plugin is built for x64 only.
- Make sure all five DLLs (`MermaidViewer.dll`, the three `Microsoft.Web.WebView2.*.dll` files, and `WebView2Loader.dll`) are in the same `MermaidViewer` subfolder.

**Panel shows "WebView2 runtime not available"**
- Install the Edge WebView2 Runtime from the link in the Prerequisites section.

**Diagram doesn't update**
- The preview refreshes on file save (Ctrl+S) and tab switch, not on every keystroke. Make sure you've saved the file.

**Panel is blank / nothing renders**
- Check that the file contains valid Mermaid syntax. Syntax errors are shown as red text in the panel.
- Try deleting `%TEMP%\MermaidViewer\` and restarting Notepad++ to re-extract the bundled mermaid.js.
