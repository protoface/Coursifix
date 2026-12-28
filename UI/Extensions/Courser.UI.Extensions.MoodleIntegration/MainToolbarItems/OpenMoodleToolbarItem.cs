using Courser.UI.Common;
using Courser.UI.Common.Interfaces;
using Courser.UI.Extensions.MoodleIntegration.Views;
using Eto.Forms;

namespace Courser.UI.Extensions.MoodleIntegration.MainToolbarItems;

public class OpenMoodleToolbarItem : IMainToolbarItem
{
    public ToolItem ToolbarItem => field ??= new ButtonToolItem((_, _) => OpenMoodle()) { Text = "Moodle" };

    private static void OpenMoodle() => Application.Instance.Services.GetRequiredService<MoodleView>().Show();
}