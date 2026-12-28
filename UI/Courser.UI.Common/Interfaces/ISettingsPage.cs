using Eto.Forms;

namespace Courser.UI.Common.Interfaces;

public interface ISettingsPage
{
    public Control Content { get; }
    public string Header { get; }
    
    public void LoadComplete() {}
    
    public bool InputsValid { get; }
}