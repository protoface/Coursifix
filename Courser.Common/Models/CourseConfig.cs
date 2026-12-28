using System.ComponentModel.DataAnnotations;
using Courser.Common.Interfaces;
using Courser.Common.Interfaces.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace Courser.Common.Models;

public class CourseConfig([FromKeyedServices("Course")] ISettingsSection section) : ConfigBase(section)
{
    private static readonly TimeSpan DefaultUpdateInterval = TimeSpan.FromMinutes(30);
    [Required]
    public required string Course { get => GetValue<string>(defaultValue: "MA-TINF26IT"); set => SetValue(value); }

    public TimeSpan UpdateInterval { get => Deserialize(defaultValue: DefaultUpdateInterval); set => SetValue(value); }
}
