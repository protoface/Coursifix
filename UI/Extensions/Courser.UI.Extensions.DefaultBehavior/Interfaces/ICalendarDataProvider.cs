using Courser.Common.Models;
using Eto.Forms;

namespace Courser.UI.Extensions.DefaultBehavior.Interfaces;

public interface ICalendarDataProvider
{
    public Task<Result<IEnumerable<IGrouping<DateTime, Lecture>>>> GetDataByDays();
    public Control LectureToContent(Lecture lecture);
    public int RangeMultiplier { get; set; }
    public Lecture? LectureReference { get; set; }
    public string WindowTitle { get; }
}