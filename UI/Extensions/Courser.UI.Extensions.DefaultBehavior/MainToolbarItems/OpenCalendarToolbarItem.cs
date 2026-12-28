using Courser.UI.Common;
using Courser.UI.Common.Interfaces;
using Courser.UI.Extensions.DefaultBehavior.Views;
using Eto.Forms;

namespace Courser.UI.Extensions.DefaultBehavior.MainToolbarItems;

public class OpenCalendarToolbarItem : IMainToolbarItem
{
    public ToolItem ToolbarItem => field ??= new ButtonToolItem((_, _) => OpenCalendarForm()) { Text = "Cal" };

    private static void OpenCalendarForm()
    {
        var application = Application.Instance;
        application.Services.GetRequiredService<CalendarForm>().ShowModal(application.MainForm);
    }
}