namespace Courser.Common.Interfaces.Settings;

public interface ISettingsManager : ISettingsSection
{
    ISettingsTransaction StartTransaction();
}