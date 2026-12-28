using System;
using Courser.UI.Common.Controls;
using Courser.UI.Host;
using Eto;
using Eto.Drawing;
using Eto.Forms;
using Eto.Mac;
using Eto.Mac.Forms.Controls;
using Eto.Mac.Forms.ToolBar;
using MonoMac.AppKit;

namespace Courser.UI.Platform.Mac
{
    class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            EntryPoint.Enter(new Application(Eto.Platforms.Mac64));
            Eto.Style.Add<GroupBoxHandler>(null, widget => widget.Control.BorderWidth = 3);
            Eto.Style.Add<GroupBoxHandler>("glow-running", widget => widget.Control.BorderColor = SystemColors.Highlight.ToNSUI());
            Eto.Style.Add<GroupBoxHandler>("glow-done", widget => widget.Control.BorderColor = Colors.LimeGreen.ToNSUI());
            Eto.Style.Add<GroupBoxHandler>("glow-upcoming", widget => widget.Control.BorderColor = SystemColors.Highlight.ToNSUI());
            
            // Eto.Style.Add<TextBoxHandler>("validation-error", widget =>
            // {
            //     widget.Control.Color = Brushes.Red;
            //     widget.Control.BorderThickness = new Thickness(2);
            // });
            // Eto.Style.Add<TextBoxHandler>("validation-valid", widget =>
            // {
            //     widget.Control.BorderBrush = Brushes.Green;
            //     widget.Control.BorderThickness = new Thickness(2);
            // });
            // Eto.Style.Add<ScrollableHandler>("no-horizontal", widget =>
            // {
            //     if (widget.Control.Child is EtoScrollViewer scrollViewer)
            //     {
            //         scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            //     }
            // });
            Eto.Style.Add<CheckToolItemHandler>(null, test =>
            {
                // var style = new Style(typeof(ToggleButton), test.Control.Style);
                // var trigger = new Trigger()
                // {
                //     Property = ToggleButton.IsCheckedProperty,
                //     Value = true
                // };
                // trigger.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.Black));
                // style.Triggers.Add(trigger);
                //
                // test.Control.Style = style;
            });

            var platform = Eto.Platform.Get(Eto.Platforms.Mac64);
            platform.Add<IStatefulBoxHandler>(() => new StatefulBoxHandler());
            // platform.Add<UI.ExtendedWebView.IHandler>(() => new ExtendedWebView());

            EntryPoint.Enter(new(platform));
        }
    }
}
