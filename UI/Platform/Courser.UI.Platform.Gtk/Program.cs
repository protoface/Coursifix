using System;
using Courser.UI.Host;
using Eto.Forms;

namespace Courser.UI.Platform.Gtk
{
    class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            EntryPoint.Enter(new Application(Eto.Platforms.Gtk));
        }
    }
}
