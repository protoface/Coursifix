using System;
using Courser.UI.Controls;

namespace Courser.UI.Wpf;

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        EtoStyling.ApplyStyling();

        var platform = Eto.Platform.Get(Eto.Platforms.Wpf);
        platform.Add<Controls.ExtendedWebView.IHandler>(() => new ExtendedWebView());
        platform.Add<IStatefulBoxHandler>(() => new StatefulBoxHandler());

        EntryPoint.Enter(new(platform));
    }
}
