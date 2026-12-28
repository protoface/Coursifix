using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Courser.Common.Interfaces.Settings;

public interface ISettingsSection : INotifyPropertyChanged
{
    public JsonValueKind ValueKind { get; }

    public ISettingsSection GetSection(string path);

    public T? GetValue<T>(string name, T? defaultValue = default);
    public T? Deserialize<T>(string name, T? defaultValue = default);
    public T GetRequiredValue<T>(string name);

    [RequiresUnreferencedCode("when using non-primitive types, properties are referenced dynamically")]
    public void ModifyValue<T>(string name,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicConstructors)]
        T? value);
}