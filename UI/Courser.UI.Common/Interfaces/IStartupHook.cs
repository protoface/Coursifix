using Eto.Forms;

namespace Courser.UI.Common.Interfaces;

public interface IStartupHook
{
    void MainWindowCostructing(Form mainWindow) {}
    void MainWindowLoaded(Form mainWindow) {}
}