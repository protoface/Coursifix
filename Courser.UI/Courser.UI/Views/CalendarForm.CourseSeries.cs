using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Courser.Common.Interfaces;
using Courser.Common.Models;
using Courser.UI.Utils;
using Eto.Forms;

namespace Courser.UI.Views;

internal sealed partial class CalendarForm
{
    internal sealed class CourseSeries(ICalendarService calendarService) : ICalendarDataProvider
    {
        public int RangeMultiplier { get; set; } = 1;
        public Lecture? LectureReference { get; set; }
        public string WindowTitle => LectureReference?.Name ?? "Course Series";

        public async Task<Result<IEnumerable<IGrouping<DateTime, Lecture>>>> GetDataByDays()
        {
            var rangeEnd = DateTimeOffset.UtcNow.Date.AddDays(7*RangeMultiplier);
            return await calendarService.GetLecturesMatchingAsync(e => e.Name == LectureReference?.Name && e.Start <= rangeEnd) switch
            {
                Lecture[] lectureArray => lectureArray.OrderBy(x => x.Start).GroupBy(x => x.Start.Date),
                Error error => error,
                _ => Array.Empty<IGrouping<DateTime, Lecture>>()
            };
        }

        public Control LectureToContent(Lecture lecture)
        {
            var textStack = new StackLayout(
                new Label { Text = lecture.Name }, 
                new Label { Text = $"{lecture.Start.LocalDateTime:t} - {lecture.End.LocalDateTime:t}" }, 
                new Label { Text = lecture.RoomsJoined, Trimming = TextTrimming.CharacterEllipsis, }
                ) { Padding = new(10, 5) };

            return new TableLayout(
                new TableRow(
                    new TableCell(textStack, true),
                    new Panel { Content = lecture.Icon.WithSize(32, 32), Padding = new(0, 10, 10, 10) }
                )
            );
        }
    }
}
