using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Courser.Common.Interfaces;
using Courser.Common.Models;
using Courser.UI.Common;
using Courser.UI.Common.Controls;
using Courser.UI.Common.Interfaces;
using Courser.UI.Common.Utils;
using Eto.Drawing;
using Eto.Forms;
using Humanizer;

namespace Courser.UI.Host.Views;

internal sealed class MainForm : Form<MainForm.MainViewModel>
{
    private IEnumerable<IStartupHook> StartupHooks { get; }
    private IIconProvider IconProvider { get; }
    private ICalendarService CalendarService { get; }

    private Task DataUpdateTask { get; }

    public MainForm(IEnumerable<IMainToolbarItem> toolItems, IEnumerable<IStartupHook> startupHooks,
        ICalendarService calendarService, IIconProvider iconProvider,
        GeneralConfig generalOptions)
    {
        StartupHooks = startupHooks;
        IconProvider = iconProvider;
        CalendarService = calendarService;

        CheckExtensionLoaderErrors();

        Topmost = generalOptions.PinOnStartup;

        Model.PropertyChanged += (_, e) =>
        {
            switch (e.PropertyName)
            {
                case nameof(MainViewModel.LectureProgress):
                    Taskbar.SetProgress(Model.LectureProgress == 0 ? TaskbarProgressState.None : TaskbarProgressState.Progress, Model.LectureProgress);
                    break;
                case nameof(MainViewModel.WindowIcon):
                    if (Model.WindowIcon != null)
                        Icon = Model.WindowIcon;
                    break;
            }
        };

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
        Icon = IconProvider.NoMoreLecturesIcon;

        Location = new((int)(Screen.WorkingArea.Width - MinimumSize.Width), (int)(Screen.WorkingArea.Height - MinimumSize.Height));

        ToolBar = new() { Items = { PinToolItem() } };
        foreach (var toolItem in toolItems)
        {
            ToolBar.Items.Add(toolItem.ToolbarItem);
        }

        ToolBar.Items.Add(SettingsToolItem());
        DataUpdateTask = Task.Run(UpdateTask);

        foreach (var startupHook in StartupHooks)
        {
            startupHook.MainWindowCostructing(this);
        }
    }

    private void CheckExtensionLoaderErrors()
    {
        if (ExtensionsLoader.LoaderExceptions is { } exception)
            ExceptionDialog.Show("Error while loading extensions", exception);
    }

    protected override void OnLoadComplete(EventArgs e)
    {
        foreach (var startupHook in StartupHooks)
        {
            startupHook.MainWindowLoaded(this);
        }

        base.OnLoadComplete(e);
    }

    private CheckToolItem PinToolItem() => new CheckToolItem() { Text = "Pin", Style = "darker" }.BindDirect(e => e.Checked, this, e => e.Topmost);
    private ButtonToolItem SettingsToolItem() => new((_, _) => Application.Instance.Services.GetRequiredService<SettingsForm>().Show()) { Text = "Setup" };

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
                                : IconProvider.NoMoreLecturesIcon
                        };

                    updateModel.Rooms = lecture.RoomsJoined;
                    break;
                case Error error:
                    updateModel = new() { CourseName = error.ToString() };
                    break;
                case null:
                    updateModel = new() { CourseName = "No lecture found" };
                    break;
            }

            UIThread.AsyncInvoke(() => Model.Update(updateModel));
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
        public Icon? WindowIcon { get; set => SetAndRaise(ref field, value); }
    }
}