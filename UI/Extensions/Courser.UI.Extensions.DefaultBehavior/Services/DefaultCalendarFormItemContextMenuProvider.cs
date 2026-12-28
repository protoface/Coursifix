using Courser.Common.Models;
using Courser.UI.Extensions.DefaultBehavior.Interfaces;
using Courser.UI.Extensions.DefaultBehavior.Views;
using Eto.Forms;

namespace Courser.UI.Extensions.DefaultBehavior.Services;

public class DefaultCalendarFormItemContextMenuProvider : ICalendarFormItemContextMenuProvider
{
    public void ExtendContextMenu(CalendarForm parentForm, ContextMenu contextMenu, Lecture? lecture)
    {
        contextMenu.Items.Add(InitContextMenuItem<CourseSeries>("Show series"));
        contextMenu.Items.Add(InitContextMenuItem<RoomLectures>("Show room"));
        return;

        ButtonMenuItem InitContextMenuItem<TProvider>(string text) where TProvider : class, ICalendarDataProvider =>
            new((_, _) => CalendarForm.FromProvider<TProvider>(parentForm, configureProvider: e => e.LectureReference = lecture).ShowModal(parentForm.Owner))
                { Text = text };
    }
}