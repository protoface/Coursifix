using Courser.Common.Interfaces;
using Courser.Common.Interfaces.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace Courser.Common.Models;

public class GeneralConfig([FromKeyedServices("General")] ISettingsSection section) : ConfigBase(section)
{
    private static readonly TimeSpan DefaultDataCacheTimeout = TimeSpan.FromMinutes(30);
    public TimeSpan DataCacheTimeout { get => Deserialize(DefaultDataCacheTimeout); set => SetValue(value); }
    public bool PinOnStartup { get => GetValue<bool>(); set => SetValue(value); }

    // public bool OpenMoodleOnStartup { get => GetValue<bool>(); set => SetValue(value); }
    public string? Email { get => GetValue<string?>(); set => SetValue(value); }
    public string? Password { get => GetValue<string?>(); set => SetValue(value); }

    public string? EmailDomain =>
        !string.IsNullOrEmpty(Email)
        && Email.Split('@', 3) is { Length: 2 } splits
        && Uri.CheckHostName(splits[1]) == UriHostNameType.Dns
            ? splits[1]
            : null;
}