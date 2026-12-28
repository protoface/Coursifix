using System;
using Courser.UI.Common.Controls;
using Courser.UI.Host;

namespace Courser.UI.Platform.Wpf;

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        EtoStyling.ApplyStyling();

        var platform = Eto.Platform.Get(Eto.Platforms.Wpf);
        platform.Add<Common.Controls.ExtendedWebView.IHandler>(() => new ExtendedWebView());
        platform.Add<IStatefulBoxHandler>(() => new StatefulBoxHandler());

        EntryPoint.Enter(new(platform));
    }
}
