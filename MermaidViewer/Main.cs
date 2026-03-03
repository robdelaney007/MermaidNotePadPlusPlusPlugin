using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Kbg.NppPluginNET.PluginInfrastructure;

namespace Kbg.NppPluginNET
{
    class Main
    {
        internal const string PluginName = "MermaidViewer";
        private static MermaidViewer.MermaidPreviewPanel _panel;
        private static int _toggleCmdId;
        private static bool _panelVisible;
        private static string _mermaidJsDir;
        private static string _pluginDir;

        public static void OnNotification(ScNotification notification)
        {
            uint code = notification.Header.Code;
            if (code == (uint)NppMsg.NPPN_BUFFERACTIVATED ||
                code == (uint)NppMsg.NPPN_FILESAVED)
            {
                RefreshPreview();
            }
        }

        internal static void CommandMenuInit()
        {
            _pluginDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            AppDomain.CurrentDomain.AssemblyResolve += ResolvePluginDependency;

            _toggleCmdId = 0;
            PluginBase.SetCommand(0, "Toggle Mermaid Preview", ToggleMermaidPanel,
                new ShortcutKey(true, true, false, System.Windows.Forms.Keys.M));

            ExtractMermaidJs();
        }

        private static Assembly ResolvePluginDependency(object sender, ResolveEventArgs args)
        {
            string name = new System.Reflection.AssemblyName(args.Name).Name + ".dll";
            string path = Path.Combine(_pluginDir, name);
            if (File.Exists(path))
                return Assembly.LoadFrom(path);
            return null;
        }

        internal static void SetToolBarIcons() { }

        internal static void PluginCleanUp()
        {
            if (_panel != null && !_panel.IsDisposed)
            {
                _panel.Dispose();
                _panel = null;
            }
        }

        private static void ToggleMermaidPanel()
        {
            try
            {
                ToggleMermaidPanelCore();
            }
            catch (Exception ex)
            {
                MessageBox.Show("MermaidViewer error:\n" + ex,
                    PluginName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ToggleMermaidPanelCore()
        {
            if (_panel == null)
            {
                _panel = new MermaidViewer.MermaidPreviewPanel(_mermaidJsDir);

                NppTbData nppTbData = new NppTbData
                {
                    hClient = _panel.Handle,
                    pszName = "Mermaid Preview",
                    dlgID = _toggleCmdId,
                    uMask = NppTbMsg.DWS_DF_CONT_RIGHT,
                    pszModuleName = PluginName,
                    hIconTab = IntPtr.Zero
                };

                IntPtr ptrNppTbData = Marshal.AllocHGlobal(Marshal.SizeOf(nppTbData));
                Marshal.StructureToPtr(nppTbData, ptrNppTbData, false);
                Win32.SendMessage(PluginBase.nppData._nppHandle,
                    (uint)NppMsg.NPPM_DMMREGASDCKDLG, 0, ptrNppTbData);
                Marshal.FreeHGlobal(ptrNppTbData);

                _panelVisible = true;
                RefreshPreview();
            }
            else if (_panelVisible)
            {
                Win32.SendMessage(PluginBase.nppData._nppHandle,
                    (uint)NppMsg.NPPM_DMMHIDE, 0, _panel.Handle);
                _panelVisible = false;
            }
            else
            {
                Win32.SendMessage(PluginBase.nppData._nppHandle,
                    (uint)NppMsg.NPPM_DMMSHOW, 0, _panel.Handle);
                _panelVisible = true;
                RefreshPreview();
            }
        }

        private static void RefreshPreview()
        {
            if (_panel == null || !_panelVisible)
                return;

            IntPtr curScintilla = PluginBase.GetCurrentScintilla();
            ScintillaGateway scintilla = new ScintillaGateway(curScintilla);

            int length;
            if (!scintilla.TryGetLengthAsInt(out length) || length <= 0)
            {
                _panel.RenderDiagram(string.Empty);
                return;
            }

            string text = scintilla.GetText(length + 1);
            _panel.RenderDiagram(text ?? string.Empty);
        }

        private static void ExtractMermaidJs()
        {
            _mermaidJsDir = Path.Combine(Path.GetTempPath(), "MermaidViewer");
            Directory.CreateDirectory(_mermaidJsDir);

            string targetPath = Path.Combine(_mermaidJsDir, "mermaid.min.js");
            if (File.Exists(targetPath))
                return;

            Assembly assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream("MermaidViewer.Resources.mermaid.min.js"))
            {
                if (stream == null)
                    return;
                using (FileStream fs = new FileStream(targetPath, FileMode.Create, FileAccess.Write))
                {
                    stream.CopyTo(fs);
                }
            }
        }
    }
}
