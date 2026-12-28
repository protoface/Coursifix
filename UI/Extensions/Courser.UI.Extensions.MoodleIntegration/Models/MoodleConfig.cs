using Courser.Common.Interfaces;
using Courser.Common.Interfaces.Settings;
using Courser.Common.Models;
using Microsoft.Extensions.DependencyInjection;

namespace Courser.UI.Extensions.MoodleIntegration.Models;

public class MoodleConfig([FromKeyedServices("Moodle")] ISettingsSection section) : ConfigBase(section)
{
    public string StartPath { get => GetValue<string?>() ?? "/my/courses.php"; set => SetValue(value); }
    public string MoodleHost { get => GetValue<string?>() ?? "moodle.dhbw.de"; set => SetValue(value); }

    public bool EnableDarkMode { get => GetValue(true); set => SetValue(value); }
    public bool OpenAtStartup { get => GetValue(false); set => SetValue(value); }
}