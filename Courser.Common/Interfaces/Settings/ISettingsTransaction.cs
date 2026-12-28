namespace Courser.Common.Interfaces.Settings;

public interface ISettingsTransaction
{
    public void AddMutation<T>(ISettingsSection section, string properyName, T newValue, Action apply);
    
    public void Commit();
    public void Rollback();
}