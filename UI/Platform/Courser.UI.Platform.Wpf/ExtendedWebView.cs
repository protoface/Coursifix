using Eto.Wpf.Forms.Controls;

namespace Courser.UI.Platform.Wpf;

public class ExtendedWebView : WebView2Handler, Common.Controls.ExtendedWebView.IHandler
{
    private const string CourserVersion = $"Courser/{GitVersionInformation.SemVer}";

    public ExtendedWebView()
    {
        Control.CoreWebView2InitializationCompleted += (_, _) =>
        {
            Control.CoreWebView2.Settings.UserAgent = $"{CourserVersion} {Control.CoreWebView2.Settings.UserAgent}";
        };
    }

    public void OpenDownloadDialog() => CoreWebView2.OpenDefaultDownloadDialog();

    public void CloseDownloadDialog() => CoreWebView2.CloseDefaultDownloadDialog();

    public bool IsDownloadsDialogOpen
    {
        get => Control.CoreWebView2.IsDefaultDownloadDialogOpen;
        set
        {
            if (value)
                OpenDownloadDialog();
            else
                CloseDownloadDialog();
        }
    }

}
