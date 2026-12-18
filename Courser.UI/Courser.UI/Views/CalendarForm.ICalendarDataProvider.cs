using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Courser.Common.Models;
using Eto.Forms;

namespace Courser.UI.Views;

internal sealed partial class CalendarForm
{
    internal interface ICalendarDataProvider
    {
        public Task<Result<IEnumerable<IGrouping<DateTime, Lecture>>>> GetDataByDays();
        public Control LectureToContent(Lecture lecture);
        public int RangeMultiplier { get; set; }
        public Lecture? LectureReference { get; set; }
        public string WindowTitle { get; }
    }
}
