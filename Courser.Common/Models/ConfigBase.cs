using System.ComponentModel;
using System.Runtime.CompilerServices;
using Courser.Common.Interfaces;
using Courser.Common.Interfaces.Settings;

namespace Courser.Common.Models;

public abstract class ConfigBase(ISettingsSection section) : IConfiguration
{
    protected ISettingsSection Section { get; } = section;

    public void OnChange(PropertyChangedEventHandler handler) => Section.PropertyChanged += handler;
    
    
    protected T? GetValue<T>([CallerMemberName] string? propertyName = null) => Section.GetValue<T>(propertyName!);
    protected T GetValue<T>(T defaultValue, [CallerMemberName] string? propertyName = null) => Section.GetValue(propertyName!, defaultValue)!;
    
    protected T? Deserialize<T>([CallerMemberName] string? propertyName = null) => Section.Deserialize<T>(propertyName!); // TODO: Add AOT compatible variants
    protected T Deserialize<T>(T defaultValue, [CallerMemberName] string? propertyName = null) => Section.Deserialize(propertyName!, defaultValue:defaultValue)!;
    
    protected void SetValue<T>(T? value, [CallerMemberName] string? propertyName = null) => Section.ModifyValue(propertyName!, value);
}