using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Courser.Common.Interfaces.Settings;

namespace Courser.Common.Services.Settings;

internal class SettingsManager : SettingsSection, ISettingsManager
{
    private readonly string _configFileName;

    public SettingsManager(string configFileName) : base(new JsonObject())
    {
        _configFileName = configFileName;
        Parent = this;
        Load();
    }

    private static readonly JsonSerializerOptions JsonSerializerOptions = new() { WriteIndented = true };

    private SettingsTransaction? RunningTransaction { get; set; }

    public ISettingsTransaction StartTransaction() => RunningTransaction = new(this);

    private void Save()
    {
        var json = BackingElement.ToJsonString(JsonSerializerOptions);
        File.WriteAllText(_configFileName, json);
    }

    private void Load()
    {
        if (!File.Exists(_configFileName)) return;

        using var settingsFileStream = File.OpenRead(_configFileName);
        BackingElement = JsonNode.Parse(settingsFileStream)!;
    }


    protected override ISettingsTransaction? CheckTransaction() => RunningTransaction;

    private sealed class SettingsTransaction(SettingsManager manager) : ISettingsTransaction
    {
        [DebuggerDisplay("{Section}:{PropertyName}")]
        private readonly record struct MutationKey(ISettingsSection Section, string PropertyName);

        [DebuggerDisplay("{Value}")]
        private readonly record struct MutationValue(object? Value, Action Mutate);

        private readonly Dictionary<MutationKey, MutationValue> _mutations = new();

        public void AddMutation<T>(ISettingsSection section, string properyName, T newValue, Action applyAction) =>
            _mutations[new(section, properyName)] = new(newValue, applyAction);

        public void Commit()
        {
            if (manager.RunningTransaction != this) throw new InvalidOperationException("This is not the newest transaction.");
            foreach (var mutation in _mutations) mutation.Value.Mutate();
            manager.Save();
        }

        public void Rollback() => _mutations.Clear();
    }
}