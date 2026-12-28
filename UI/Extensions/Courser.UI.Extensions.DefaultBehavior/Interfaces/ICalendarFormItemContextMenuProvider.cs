using Courser.Common.Models;
using Courser.UI.Extensions.DefaultBehavior.Views;
using Eto.Forms;

namespace Courser.UI.Extensions.DefaultBehavior.Interfaces;

public interface ICalendarFormItemContextMenuProvider
{
    public void ExtendContextMenu(CalendarForm parentForm, ContextMenu contextMenu, Lecture? lecture);
}