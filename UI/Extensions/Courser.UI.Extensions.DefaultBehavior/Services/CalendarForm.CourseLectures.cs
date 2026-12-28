using Courser.Common.Interfaces;
using Courser.Common.Models;
using Courser.UI.Common.Utils;
using Courser.UI.Extensions.DefaultBehavior.Interfaces;
using Eto.Forms;

// using Microsoft.Extensions.Options;

namespace Courser.UI.Extensions.DefaultBehavior.Services;

internal sealed class CourseLectures(ICalendarService calendarService, CourseConfig courseConfig) : ICalendarDataProvider
{
    public int RangeMultiplier { get; set; } = 1;
    public Lecture? LectureReference { get; set; }
    public string WindowTitle => courseConfig.Course;

    public async Task<Result<IEnumerable<IGrouping<DateTime, Lecture>>>> GetDataByDays()
    {
        var date = DateTimeOffset.UtcNow.Date;
        // return await appApi.GetAllLectures() switch
        // {
        //     Error error => error,
        //     Lecture[] lectures => lectures.OrderBy(x => x.Start).Take(100*RangeMultiplier).GroupBy(x => x.Start.Date).ToArray(),
        // };

        return await calendarService.GetLecturesInAsync(date, date.AddDays(7 * RangeMultiplier), 100) switch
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
            new Label { Text = lecture.RoomsJoined, Trimming = TextTrimming.CharacterEllipsis, },
            new Label { Text = lecture.Course, Trimming = TextTrimming.CharacterEllipsis, }
        ) { Padding = new(10, 5) };

        return new TableLayout(
            new TableRow(
                new TableCell(textStack, true),
                new Panel { Content = lecture.Icon.WithSize(32, 32), Padding = new(0, 10, 10, 10) }
            )
        );
    }
}