using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Courser.Common.Interfaces;
using Courser.Common.Models;
using Courser.UI.Utils;
using Eto.Drawing;
using Eto.Forms;
using Humanizer;
using Microsoft.Extensions.Options;

namespace Courser.UI.Views;

internal sealed class MainForm : Form<MainForm.MainViewModel>
{
    private readonly IOptionsMonitor<CourseConfig> _options;
    private ICalendarService CalendarService { get; }
    private CourseConfig CourseConfig => _options.CurrentValue;
    private Task DataUpdateTask { get; }


    public MainForm(ICalendarService calendarService, IOptionsMonitor<CourseConfig> options)
    {
        _options = options;
        CalendarService = calendarService;

        Model.PropertyChanged += (_, e) =>
        {
            switch (e.PropertyName)
            {
                case nameof(MainViewModel.LectureProgress):
                    Taskbar.SetProgress(Model.LectureProgress == 0 ? TaskbarProgressState.None : TaskbarProgressState.Progress, Model.LectureProgress);
                    break;
            }
        };
        this.BindDataContext(e => e.Icon, (MainViewModel m) => m.WindowIcon);

        Title = "Courser";
        MinimumSize = new(250, 150);

        DynamicLayout layout = new() { Padding = new(10, 5, 10, 0) };
        layout.Add(null);
        layout.Add(new Label().Bind(this, e => e.TextBinding, m => m.CourseName));
        layout.AddSeparateRow(xscale: true, controls:
            [
                new Label().Bind(this, e => e.TextBinding, m => m.FormattedTime),
                null,
                new Label().Bind(this, e => e.TextBinding, m => m.LectureProgress, e => e.Convert(v => $"{100 * v:F2}%"))
            ]
        );
        layout.Add(new Label().Bind(this, e => e.TextBinding, m => m.Rooms));
        layout.Add(null);

        Content = layout;
        Icon = Icons.DiamondIcon;

        Location = new((int)(Screen.WorkingArea.Width - MinimumSize.Width), (int)(Screen.WorkingArea.Height - MinimumSize.Height));

        ToolBar = new()
        {
            Items =
            {
                PinToolItem(),
                CalendarToolItem(),
                MoodleToolItem(),
                SettingsToolItem(),
            }
        };

        if (OpenInCodeToolItem(calendarService) is { } openInCode)
            ToolBar.Items.Add(openInCode);

        DataUpdateTask = Task.Run(UpdateTask);
    }

    private Command? OpenInCodeToolItem(ICalendarService calendarService)
    {
        if (CourseConfig.NotesRoot is null)
            return null;

        var openInCode = new Command { ToolBarText = "Open in Code", Shortcut = Application.Instance.CommonModifier | Keys.O };
        openInCode.Executed += async (_, _) =>
        {
            switch (await calendarService.GetNextEndingLectureAsync())
            {
                case Lecture lecture:
                    {
                        var lectureDirectory = Path.Combine(CourseConfig.NotesRoot, lecture.Name, DateTime.Today.ToString("dd.MM.yy", CultureInfo.InvariantCulture));
                        var notesFile = Path.Combine(lectureDirectory, "notes.typ");
                        Process.Start(@"C:\Program Files\Microsoft VS Code\Code.exe", [notesFile]);
                        break;
                    }
            }
        };
        return openInCode;
    }

    private CheckToolItem PinToolItem() => new(new((s, _) => Topmost = ((CheckCommand)s!).Checked)) { Text = "Pin", Style = "darker" };
    private ButtonToolItem CalendarToolItem() => new((_, _) => Services.Get<CalendarForm>().ShowModalAsync(this)) { Text = "Cal" };
    private ButtonToolItem MoodleToolItem() => new((_, _) => Services.Get<MoodleView>().Show()) { Text = "Moodle" };
    private ButtonToolItem SettingsToolItem() => new((_, _) => Services.Get<SettingsForm>().Show()) { Text = "Setup" };

    private async Task UpdateTask()
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        do
        {
            MainViewModel updateModel;
            switch (await CalendarService.GetNextEndingLectureAsync())
            {
                case Lecture lecture:

                    var now = DateTimeOffset.UtcNow;

                    updateModel = (now - lecture.Start) / (lecture.End - lecture.Start) is >= 0 and var elapsedLecturePercent
                        ? new()
                        {
                            CourseName = lecture.Name,
                            FormattedTime = ParseRunningLecture(lecture, now),
                            LectureProgress = (float)elapsedLecturePercent,
                            WindowIcon = lecture.Icon
                        }
                        : new()
                        {
                            CourseName = $"Next: {lecture.Name}",
                            FormattedTime = ParseUpcomingLecture(lecture, now),
                            WindowIcon = lecture.Start.LocalDateTime.DayOfYear == now.LocalDateTime.DayOfYear
                                ? lecture.Icon
                                : Icons.DiamondIcon
                        };

                    updateModel.Rooms = lecture.RoomsJoined;
                    break;
                case Error error:
                    updateModel = new() { CourseName = error.Message };
                    break;
                case null:
                    updateModel = new() { CourseName = "No lecture found" };
                    break;
            }

            Utils.UI.AsyncInvoke(() => Model.Update(updateModel));
            // ticker++;

        } while (await timer.WaitForNextTickAsync());
        return;


        string ParseRunningLecture(Lecture lecture, DateTimeOffset compareDate) => compareDate.TimeOfDay.TotalSeconds % 4 >= 2
            ? $"Ende: {lecture.End.LocalDateTime:t}"
            : $"noch {(lecture.End.LocalDateTime - compareDate).Humanize(precision: 2, minUnit: TimeUnit.Second)}";

        string ParseUpcomingLecture(Lecture lecture, DateTimeOffset compareDate) => compareDate.TimeOfDay.TotalSeconds % 4 >= 2
            ? lecture.Start.Humanize(dateToCompareAgainst: compareDate.LocalDateTime)
            : "Start: " + lecture.Start.LocalDateTime.ToString(lecture.Start.Date == compareDate.Date ? "t" : "g", CultureInfo.CurrentCulture);
    }

    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)]
    internal class MainViewModel : ViewModel<MainViewModel>
    {
        public string? CourseName { get; set => SetAndRaise(ref field, value); }
        public string? FormattedTime { get; set => SetAndRaise(ref field, value); }
        public string? Rooms { get; set => SetAndRaise(ref field, value); }
        public float LectureProgress { get; set => SetAndRaise(ref field, value); }
        public Icon WindowIcon { get; set => SetAndRaise(ref field, value); } = Icons.ErrorIcon;
    }

}
