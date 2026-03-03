using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace MermaidViewer
{
    public class MermaidPreviewPanel : Form
    {
        private WebView2 _webView;
        private Label _fallbackLabel;
        private bool _webViewReady;
        private string _pendingDiagram;
        private readonly string _mermaidJsDir;

        public MermaidPreviewPanel(string mermaidJsDir)
        {
            _mermaidJsDir = mermaidJsDir;
            Text = "Mermaid Preview";
            InitializeComponents();
            InitializeWebView();
        }

        private void InitializeComponents()
        {
            _fallbackLabel = new Label
            {
                Text = "Initializing Mermaid Preview...",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            Controls.Add(_fallbackLabel);

            _webView = new WebView2
            {
                Dock = DockStyle.Fill,
                Visible = false
            };
            Controls.Add(_webView);
        }

        private async void InitializeWebView()
        {
            try
            {
                string userDataDir = Path.Combine(Path.GetTempPath(), "MermaidViewer", "WebView2Data");
                CoreWebView2Environment env = await CoreWebView2Environment.CreateAsync(
                    null, userDataDir, null);
                await _webView.EnsureCoreWebView2Async(env);

                _webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                    "mermaid.local", _mermaidJsDir,
                    CoreWebView2HostResourceAccessKind.Allow);

                WriteHtmlTemplate();

                _webView.CoreWebView2.NavigationCompleted += OnNavigationCompleted;
                _webView.CoreWebView2.Navigate("https://mermaid.local/index.html");
            }
            catch (Exception ex)
            {
                _fallbackLabel.Text = "WebView2 runtime not available.\n" +
                    "Install Microsoft Edge WebView2 Runtime.\n\n" + ex.Message;
            }
        }

        private void OnNavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            _webViewReady = true;
            _fallbackLabel.Visible = false;
            _webView.Visible = true;
            _webView.BringToFront();

            if (_pendingDiagram != null)
            {
                string diagram = _pendingDiagram;
                _pendingDiagram = null;
                RenderDiagram(diagram);
            }
        }

        private void WriteHtmlTemplate()
        {
            string htmlPath = Path.Combine(_mermaidJsDir, "index.html");
            string html = @"<!DOCTYPE html>
<html>
<head>
<meta charset=""utf-8"">
<style>
  * { margin: 0; padding: 0; box-sizing: border-box; }
  html, body { width: 100%; height: 100%; overflow: hidden; background: #fff; font-family: sans-serif; }
  #container {
    width: 100%; height: 100%;
    overflow: hidden; cursor: grab;
    display: flex; align-items: center; justify-content: center;
  }
  #container.dragging { cursor: grabbing; }
  #diagram {
    transform-origin: 0 0;
    transition: none;
  }
  #error {
    display: none; color: #c00; padding: 20px;
    font-size: 14px; white-space: pre-wrap;
  }
  #placeholder {
    color: #999; font-size: 16px;
  }
</style>
</head>
<body>
<div id=""container"">
  <div id=""diagram""></div>
  <div id=""error""></div>
  <div id=""placeholder"">Open a file with Mermaid syntax and save to preview</div>
</div>
<script src=""https://mermaid.local/mermaid.min.js""></script>
<script>
  mermaid.initialize({ startOnLoad: false, securityLevel: 'loose', theme: 'default' });

  let scale = 1, translateX = 0, translateY = 0;
  let isDragging = false, startX = 0, startY = 0, startTX = 0, startTY = 0;
  const container = document.getElementById('container');
  const diagram = document.getElementById('diagram');
  const errorDiv = document.getElementById('error');
  const placeholder = document.getElementById('placeholder');

  function applyTransform() {
    diagram.style.transform = 'translate(' + translateX + 'px, ' + translateY + 'px) scale(' + scale + ')';
  }

  function resetView() {
    scale = 1; translateX = 0; translateY = 0;
    applyTransform();
  }

  container.addEventListener('wheel', function(e) {
    e.preventDefault();
    const rect = container.getBoundingClientRect();
    const mouseX = e.clientX - rect.left;
    const mouseY = e.clientY - rect.top;
    const delta = e.deltaY > 0 ? 0.9 : 1.1;
    const newScale = Math.min(Math.max(scale * delta, 0.1), 10);
    translateX = mouseX - (mouseX - translateX) * (newScale / scale);
    translateY = mouseY - (mouseY - translateY) * (newScale / scale);
    scale = newScale;
    applyTransform();
  }, { passive: false });

  container.addEventListener('mousedown', function(e) {
    if (e.button !== 0) return;
    isDragging = true;
    startX = e.clientX; startY = e.clientY;
    startTX = translateX; startTY = translateY;
    container.classList.add('dragging');
  });

  window.addEventListener('mousemove', function(e) {
    if (!isDragging) return;
    translateX = startTX + (e.clientX - startX);
    translateY = startTY + (e.clientY - startY);
    applyTransform();
  });

  window.addEventListener('mouseup', function() {
    isDragging = false;
    container.classList.remove('dragging');
  });

  container.addEventListener('dblclick', function() {
    resetView();
  });

  let renderCount = 0;

  async function renderDiagram(text) {
    if (!text || text.trim() === '') {
      diagram.innerHTML = '';
      errorDiv.style.display = 'none';
      placeholder.style.display = 'block';
      return;
    }
    placeholder.style.display = 'none';
    try {
      renderCount++;
      const id = 'mermaid-' + renderCount;
      const { svg } = await mermaid.render(id, text.trim());
      diagram.innerHTML = svg;
      errorDiv.style.display = 'none';
      resetView();
    } catch (e) {
      // mermaid.render creates a temp element on error; clean it up
      const badEl = document.getElementById('d' + 'mermaid-' + renderCount);
      if (badEl) badEl.remove();
      errorDiv.textContent = 'Mermaid syntax error:\n' + (e.message || e);
      errorDiv.style.display = 'block';
      diagram.innerHTML = '';
    }
  }
</script>
</body>
</html>";
            File.WriteAllText(htmlPath, html, System.Text.Encoding.UTF8);
        }

        public async void RenderDiagram(string text)
        {
            if (!_webViewReady)
            {
                _pendingDiagram = text;
                return;
            }

            string escaped = text
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\t", "\\t");

            try
            {
                await _webView.CoreWebView2.ExecuteScriptAsync(
                    "renderDiagram(\"" + escaped + "\")");
            }
            catch (Exception)
            {
                // WebView2 may be disposed during shutdown
            }
        }
    }
}
