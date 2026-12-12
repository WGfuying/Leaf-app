using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace LeafDesktop;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var form = new MainForm();
        Application.Run(form);
    }
}

internal sealed class MainForm : Form
{
    private readonly WebView2 _webView = new();

    public MainForm()
    {
        Text = "Leaf.";
        Width = 1280;
        Height = 800;
        MinimumSize = new Size(720, 520);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = System.Drawing.Color.FromArgb(245, 243, 238); // 暖米纸底，继承 Web 版视觉基线

        Controls.Add(_webView);
        _webView.Dock = DockStyle.Fill;

        Shown += MainForm_Shown;
    }

    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        try
        {
            // 用户数据放 LocalAppData，卸载干净、不污染文档目录
            var userData = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Leaf-app", "WebView2Data");
            Directory.CreateDirectory(userData);

            var env = await CoreWebView2Environment.CreateAsync(userDataFolder: userData);
            await _webView.EnsureCoreWebView2Async(env);

            // 关掉开发者工具与右键菜单，保持"工具而非平台"的克制
            _webView.CoreWebView2.Settings.AreDevToolsEnabled = false;
            _webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;

            // 离线加载本地 index.html —— 零网络依赖
            var appDir = AppContext.BaseDirectory;
            var index = Path.Combine(appDir, "app", "index.html");
            if (!File.Exists(index))
            {
                MessageBox.Show($"找不到应用资源：\n{index}", "Leaf.",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            _webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "leaf.local", Path.Combine(appDir, "app"),
                CoreWebView2HostResourceAccessKind.Allow);

            _webView.CoreWebView2.Navigate("https://leaf.local/index.html");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"启动失败：\n{ex.Message}", "Leaf.",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }
}
