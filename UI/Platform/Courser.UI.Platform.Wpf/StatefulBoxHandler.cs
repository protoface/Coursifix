using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Courser.UI.Common.Controls;
using Eto;
using Eto.Drawing;
using Eto.Forms;
using Eto.Wpf.Forms.Controls;

namespace Courser.UI.Platform.Wpf;

[Handler(typeof(IStatefulBoxHandler))]
public class StatefulBoxHandler : PanelHandler, IStatefulBoxHandler
{
    public Control Item { get; set; } = new Panel();
    public Panel IconPanel { get; } = new Panel() { Width = 32};
    public ObservableCollection<string> CurrentValidationErrors { get; } = [];

    public StatefulBoxHandler()
    {
        CurrentValidationErrors.CollectionChanged += (_, args) =>
        {
            IconPanel.Content = args.Action switch
            {
                NotifyCollectionChangedAction.Add => SystemIcons.Get(SystemIconType.Error, SystemIconSize.Large).WithSize(32, Item.Height),
                NotifyCollectionChangedAction.Reset => new Panel() { Size = new(32, Item.Height)},
                _ => IconPanel.Content
            };
            IconPanel.ToolTip = string.Join(Environment.NewLine, CurrentValidationErrors);
        };
    }
}
