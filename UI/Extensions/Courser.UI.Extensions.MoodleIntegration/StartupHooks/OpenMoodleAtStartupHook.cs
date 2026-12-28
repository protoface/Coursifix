using Courser.UI.Common;
using Courser.UI.Common.Interfaces;
using Courser.UI.Extensions.MoodleIntegration.Models;
using Courser.UI.Extensions.MoodleIntegration.Views;
using Eto.Forms;

namespace Courser.UI.Extensions.MoodleIntegration.StartupHooks;

public class OpenMoodleAtStartupHook(MoodleConfig config): IStartupHook
{
    public void MainWindowLoaded(Form mainWindow)
    {
        if(!config.OpenAtStartup) return;
        Application.Instance.Services.GetRequiredService<MoodleView>().Show();
    }
}