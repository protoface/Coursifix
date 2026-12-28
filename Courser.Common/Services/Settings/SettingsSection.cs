using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;
using Courser.Common.Interfaces.Settings;

namespace Courser.Common.Services.Settings;

internal class SettingsSection(JsonNode backingElement) : ISettingsSection
{
    protected JsonNode BackingElement { get; set; } = backingElement;
    internal SettingsSection? Parent;

    public JsonValueKind ValueKind => BackingElement.GetValueKind();

    public ISettingsSection GetSection(string path)
    {
        if (ValueKind != JsonValueKind.Object) throw new InvalidOperationException("cant access child-section on non-section object");
        if (string.IsNullOrWhiteSpace(path) || path.StartsWith(':')) throw new ArgumentException("empty section", nameof(path));
        var segments = path.Split(':', 2);
        ISettingsSection result = new SettingsSection(BackingElement[segments[0]] ??= new JsonObject()) { Parent = this };
        if (segments.Length == 2)
            result = result.GetSection(segments[1]);
        return result;
    }

    public T? GetValue<T>(string name, T? defaultValue = default) => BackingElement[name] is { } node ? node.GetValue<T>() : defaultValue;
    public T? Deserialize<T>(string name, T? defaultValue = default) => BackingElement[name] is { } node ? node.Deserialize<T>() : defaultValue;
    public T GetRequiredValue<T>(string name) => GetValue<T>(name) ?? throw new InvalidOperationException($"Missing required value {name}");

    [RequiresUnreferencedCode("when using non-primitive types, properties are referenced dynamically")]
    public void ModifyValue<T>(string name,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicConstructors)]
        T? value)
    {
        if (CheckTransaction() is not { } transaction) return;
        transaction.AddMutation(this, name, value, () => ApplyMutation(name, JsonValue.Create(value)));
    }

    protected virtual ISettingsTransaction? CheckTransaction() =>
        Parent?.CheckTransaction() ?? throw new InvalidOperationException("Changes can only be applied with a transaction running");

    private void ApplyMutation(string name, JsonValue? newValue)
    {
        BackingElement[name] = newValue;
        PropertyChanged?.Invoke(this, new(name));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}