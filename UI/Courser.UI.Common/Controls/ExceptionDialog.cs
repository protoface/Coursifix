using Courser.Common;
using Courser.UI.Common.Interfaces;
using Eto.Drawing;
using Eto.Forms;
using Eto.Forms.ThemedControls;

namespace Courser.UI.Common.Controls;

public class ExceptionDialog : ThemedMessageBox
{
    public static void Show(Exception ex, Size? maxStartSize = null) => Show("Unhandled exception occured", ex, maxStartSize);
    public static void Show(string header, Exception ex, Size? maxStartSize = null) => Show(header, ex.ToString(), maxStartSize);

    public static void Show(string header, string content, Size? maxStartSize = null)
    {
        var exceptionDialog = new ExceptionDialog(header, content);
        if (maxStartSize is { } max) exceptionDialog.MaxStartSize = max;
        exceptionDialog.ShowModal();
    }


    private string ErrorMessage { get; }

    private Size MaxStartSize { get; set; } = new(600, 400);

    private ExceptionDialog(string header, string errorMessage)
    {
        ErrorMessage = errorMessage;

        Icon = Application.Instance.Services.GetRequiredService<IIconProvider>().ErrorIcon;
        Title = header;
        Content = new TableLayout(
            TableRow.Scaled(
                new Scrollable
                {
                    Content = ErrorMessage,
                    Border = BorderType.None,
                    MinimumSize = Size.Empty
                }),
            new StackLayout(
                new StackLayoutItem(new Panel(), true), CopyButton, OkButton)
            {
                Orientation = Orientation.Horizontal,
                Spacing = 5
            })
        {
            Padding = new(5)
        };
        DefaultButton = AbortButton = OkButton;

        Closeable = ShowInTaskbar = Topmost = Resizable = true;
    }

    private Button CopyButton => field ??= new(CopyToClipboard) { Text = "Copy Message" };
    private Button OkButton => field ??= new(CloseDialog) { Text = "Ok" };

    private void CopyToClipboard(object? sender, EventArgs e)
    {
        Clipboard.Instance.Text = ErrorMessage;
        var button = ((Button)sender!);
        button.BackgroundColor = Application.Instance.Theme.ThemeStyle == ThemeStyle.Dark ? Colors.DarkGreen : Colors.LightGreen;
    }

    private void CloseDialog(object? sender, EventArgs e) => Close();

    protected override void OnLoadComplete(EventArgs e)
    {
        Size = Size.Min(Size, MaxStartSize);

        base.OnLoadComplete(e);
    }
}