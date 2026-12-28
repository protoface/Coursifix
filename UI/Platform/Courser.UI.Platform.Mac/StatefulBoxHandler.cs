using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Courser.UI.Common.Controls;
using Eto;
using Eto.Drawing;
using Eto.Forms;
using Eto.Mac;
using Eto.Mac.Forms.Controls;
using MonoMac.AppKit;

namespace Courser.UI.Platform.Mac;

[Handler(typeof(IStatefulBoxHandler))]
public class StatefulBoxHandler : PanelHandler, IStatefulBoxHandler
{
    public Control Item { get; set; } = new Panel();
    public Panel IconPanel { get; } = new();
    public ObservableCollection<string> CurrentValidationErrors { get; } = [];

    public StatefulBoxHandler()
    {
        CurrentValidationErrors.CollectionChanged += (_, args) =>
        {
            IconPanel.Content = args.Action switch
            {
                NotifyCollectionChangedAction.Add => NSImage.ImageNamed(NSImageName.Caution).ToEto(),
                NotifyCollectionChangedAction.Reset => new Panel(),
                _ => IconPanel.Content
            };
            IconPanel.ToolTip = string.Join(Environment.NewLine, CurrentValidationErrors);
        };
    }
}
