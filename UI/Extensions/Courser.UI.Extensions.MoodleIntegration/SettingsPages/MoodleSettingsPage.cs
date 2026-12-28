using Courser.UI.Common.Interfaces;
using Courser.UI.Common.Utils;
using Courser.UI.Extensions.MoodleIntegration.Models;
using Eto.Forms;

namespace Courser.UI.Extensions.MoodleIntegration.SettingsPages;

public class MoodleSettingsPage : ISettingsPage
{
    public Control Content { get; }
    public string Header { get; }
    public bool InputsValid => true;

    public MoodleSettingsPage(MoodleConfig config)
    {
        Header = "Moodle";
        Content = StackLayout.Stretched(
            new Label { Text = "Open Moodle at Startup" },
            new CheckBox().BindDirect(e => e.Checked, config, e => e.OpenAtStartup),
            new Label { Text = "Enable Dark mode injection" },
            new CheckBox().BindDirect(e => e.Checked, config, e => e.EnableDarkMode)
        );
    }
}