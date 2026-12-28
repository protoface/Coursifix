using Courser.Common.Interfaces;
using Courser.Common.Models;
using Courser.UI.Common.Utils;
using Courser.UI.Extensions.DefaultBehavior.Interfaces;
using Eto.Forms;

namespace Courser.UI.Extensions.DefaultBehavior.Services;

internal class RoomLectures(IDhbwAppApi dhbwApi, CourseConfig courseConfig) : ICalendarDataProvider
{
    public async Task<Result<IEnumerable<IGrouping<DateTime, Lecture>>>> GetDataByDays()
    {
        if (LectureReference is not { Rooms: { Length: > 0 } rooms })
            return Array.Empty<IGrouping<DateTime, Lecture>>();

        var today = DateTimeOffset.UtcNow.Date;
        var rangeEnd = today.AddDays(1 * RangeMultiplier);

        var lectures = new List<Lecture>();
        foreach (var room in rooms)
        {
            switch (await dhbwApi.GetRoomOccupancy(courseConfig.Course.Split('-', 2)[0], room, today, rangeEnd))
            {
                case RoomOccupancy[] roomOccupancies:
                    lectures.AddRange(
                        roomOccupancies.GroupBy(e => (e.StartTime, e.EndTime, e.LectureName))
                            .Select(e => new Lecture()
                            {
                                Id = -1,
                                Name = e.Key.LectureName,
                                Rooms = [room],
                                Start = e.Key.StartTime,
                                End = e.Key.EndTime,
                                Course = string.Join(", ", e.Select(x => x.CourseName))
                            }));
                    break;
                case Error error:
                    lectures.Add(new()
                    {
                        Id = -1,
                        Name = $"Error: {error.Message}",
                        Rooms = [room],
                        Start = DateTime.MinValue,
                        End = DateTime.MaxValue,
                        Course = "System"
                    });
                    break;
            }
        }

        return lectures.OrderBy(e => e.Start).GroupBy(e => e.Start.Date);
    }

    public Control LectureToContent(Lecture lecture)
    {
        var textStack = new StackLayout(
            new Label { Text = lecture.Name },
            new Label { Text = $"{lecture.Start.LocalDateTime:t} - {lecture.End.LocalDateTime:t}" },
            new Label { Text = lecture.Course, Trimming = TextTrimming.CharacterEllipsis, }
        ) { Padding = new(10, 5) };

        return new TableLayout(
            new TableRow(
                new TableCell(textStack, true),
                new Panel { Content = lecture.Icon.WithSize(32, 32), Padding = new(0, 10, 10, 10) }
            )
        );
    }

    public int RangeMultiplier { get; set; } = 1;
    public Lecture? LectureReference { get; set; }
    public string WindowTitle => LectureReference?.RoomsJoined ?? "Room Lectures";
}