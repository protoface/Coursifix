using System.Diagnostics.CodeAnalysis;
using Courser.UI.Common.Controls;
using Courser.UI.Extensions.MoodleIntegration.Interfaces;
using Courser.UI.Extensions.MoodleIntegration.Models;
using Eto.Forms;

namespace Courser.UI.Extensions.MoodleIntegration.Views;

public class MoodleView : Form
{
    private readonly MoodleConfig _moodleConfig;
    private readonly IMoodleJavascriptProvider _javascriptProvider;

    private Uri MoodleStartUri => new UriBuilder(Uri.UriSchemeHttps, _moodleConfig.MoodleHost) { Path = _moodleConfig.StartPath }.Uri;

    private TabControl _tabControl;

    public MoodleView(MoodleConfig moodleConfig, IMoodleJavascriptProvider javascriptProvider)
    {
        _moodleConfig = moodleConfig;
        _javascriptProvider = javascriptProvider;

        MinimumSize = new(800, 600);

        Content = InitTabControl();

        AddPage(MoodleStartUri);
    }

    private MoodleView(MoodleView parent, WebViewTab page)
    {
        _javascriptProvider = parent._javascriptProvider;
        _moodleConfig = parent._moodleConfig;

        MinimumSize = new(800, 600);

        Content = InitTabControl();
        _tabControl.Pages.Add(page);
    }

    [MemberNotNull(nameof(_tabControl))]
    private TabControl InitTabControl()
    {
        _tabControl = new()
        {
            ContextMenu = new()
            {
                Items =
                {
                    new CheckMenuItem((s, _) => Topmost = ((CheckMenuItem)s!).Checked) { Text = "Pin" },
                    new ButtonMenuItem((_, _) => _tabControl!.SelectedPage = AddPage(MoodleStartUri)) { Text = "New tab" }
                }
            }
        };
        _tabControl.SelectedIndexChanged += (_, _) => Title = _tabControl.SelectedPage?.Text ?? "Coursifix Moodle";
        return _tabControl;
    }

    private WebViewTab AddPage(Uri uri)
    {
        var webViewTab = new WebViewTab(this, uri);
        _tabControl.Pages.Add(webViewTab);
        return webViewTab;
    }


    private class WebViewTab : TabPage
    {
        private MoodleView Host { get; }
        private readonly ExtendedWebView _webView;

        public WebViewTab(MoodleView host, Uri uri)
        {
            Host = host;
            _webView = host.InitWebView(uri);
            _webView.DocumentTitleChanged += (_, e) =>
            {
                Text = e.Title;
                if (((TabControl)Parent).SelectedPage == this)
                {
                    Host.Title = e.Title;
                }
            };
            Content = _webView;
            ContextMenu = new()
            {
                Items =
                {
                    DetachContextItem(),
                    CloseContextItem(),
                    CloseOthersContextItem(),
                    DownloadsContextItem()
                }
            };
        }

        private ButtonMenuItem DetachContextItem() => new((_, _) =>
        {
            ((TabControl)Parent).Pages.Remove(this);
            new MoodleView(Host, this).Show();
        }) { Text = "Detach" };

        private ButtonMenuItem CloseContextItem() => new((_, _) => Detach()) { Text = "Close" };

        private ButtonMenuItem CloseOthersContextItem() => new((_, _) =>
        {
            foreach (var page in ((TabControl)Parent).Pages.Where(e => e != this).ToArray())
                page.Detach();
        }) { Text = "Close others" };

        private ButtonMenuItem DownloadsContextItem() => new((_, _) => _webView.IsDownloadsDialogOpen ^= true) { Text = "Downloads" };

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Buttons is MouseButtons.Middle)
            {
                Detach();
                e.Handled = true;
            }

            base.OnMouseUp(e);
        }
    }


    private ExtendedWebView InitWebView(Uri uri)
    {
        ExtendedWebView webView = new() { Url = uri, TabStop = false };

        webView.DocumentLoading += async (_, e) => await HandleDocumentLoad(e.Uri);
        webView.DocumentLoaded += async (_, e) => await HandleDocumentLoad(e.Uri);

        webView.OpenNewWindow += (_, e) =>
        {
            if (!e.Uri.IsFile && Path.GetExtension(e.Uri.Segments.Last()) is not ({ Length: 0 } or ".php" or ".html"))
                webView.Url = e.Uri;
            else
                _tabControl.SelectedPage = AddPage(e.Uri);

            e.Cancel = true;
        };

        return webView;

        async Task HandleDocumentLoad(Uri loadedDocUri)
        {
            if (loadedDocUri.Host != _moodleConfig.MoodleHost) // Don't do anything if we're not in moodle
                return;

            if (_javascriptProvider.GetJavascriptForPath(loadedDocUri.AbsolutePath) is { } script)
                await webView.ExecuteScriptAsync(script);
        }
    }
}