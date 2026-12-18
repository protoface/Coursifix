using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Courser.Common.Models;
using Courser.UI.Utils;
using Eto.Drawing;
using Eto.Forms;

namespace Courser.UI.Views;

internal sealed partial class CalendarForm : Dialog
{
    private static readonly Font HeaderFont = Fonts.Monospace(10);
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private ICalendarDataProvider DataProvider { get; }

    private readonly StackLayout _stackLayout;

    public CalendarForm(ICalendarDataProvider dataProvider)
    {
        DataProvider = dataProvider;
        Title = DataProvider.WindowTitle;

        Resizable = true;
        ShowInTaskbar = true;

        Size = new(250, 400);
        Content = new StackLayout(
            new Scrollable
            {
                Style = "no-horizontal",
                Border = BorderType.None,
                Content = _stackLayout = new()
                {
                    HorizontalContentAlignment = HorizontalAlignment.Stretch,
                    Padding = new(0, 5, 0, 0),
                }
            },
            new StackLayoutItem(new Panel(), expand: true), // fill empty space
            new Button(LoadMoreEntries) { Text = "Load more" }
        ) { HorizontalContentAlignment = HorizontalAlignment.Stretch };

    }

    protected override void OnOwnerChanged(EventArgs e)
    {
        var bounds = new Rectangle(Owner.Location, Size);
        var displayBounds = Screen.WorkingArea;
        if (!displayBounds.Contains(bounds))
        {
            if (bounds.Bottom > displayBounds.Bottom)
                bounds.Offset(0, -(int)(bounds.Bottom - displayBounds.Bottom));
            else if (bounds.Top < displayBounds.Top)
                bounds.Offset(0, (int)(displayBounds.Top - bounds.Top));
            if (bounds.Right > displayBounds.Right)
                bounds.Offset(-(int)(bounds.Right - displayBounds.Right), 0);
            else if (bounds.Left < displayBounds.Left)
                bounds.Offset((int)(displayBounds.Left - bounds.Left), 0);
        }
        Bounds = bounds;
        base.OnOwnerChanged(e);
    }

    protected override void OnShown(EventArgs e)
    {
        _ = Task.Run(UpdateFunc);
        base.OnShown(e);
    }

    private async Task UpdateFunc()
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
        do
        {
            await UpdateEntries();
        } while (await timer.WaitForNextTickAsync(_cancellationTokenSource.Token));
    }

    private async Task UpdateEntries()
    {
        var now = DateTimeOffset.Now;
        var today = now.Date;
        var tomorrow = today.AddDays(1);

        var lectureStack = await GetLectureStack(now, tomorrow).ToArrayAsync();

        Utils.UI.Invoke(() =>
        {
            _stackLayout.SuspendLayout();
            _stackLayout.Items.Clear();
            foreach (var item in lectureStack)
                _stackLayout.Items.Add(item);
            _stackLayout.ResumeLayout();
        });
    }


    private async IAsyncEnumerable<StackLayoutItem> GetLectureStack(DateTimeOffset now, DateTime tomorrow)
    {
        switch (await DataProvider.GetDataByDays())
        {
            case IEnumerable<IGrouping<DateTime, Lecture>> lectureDays:
                foreach (var day in lectureDays)
                {
                    yield return Utils.UI.Get(() => new Panel
                    {
                        Content = new Label()
                        {
                            Font = HeaderFont,
                            TextAlignment = TextAlignment.Center,
                            Text = day.Key.ToString("dddd, d/MM/yy", CultureInfo.CurrentUICulture)
                        },
                        Padding = new(0, 5, 0, 0)
                    });
                    foreach (var lecture in day)
                    {
                        yield return Utils.UI.Get(() => new Panel()
                        {
                            Content = new GroupBox()
                            {
                                Style = (lecture.Start < now && lecture.End < now)
                                    ? "glow-done"
                                    : (lecture.Start < now)
                                        ? "glow-running"
                                        : (lecture.Start < tomorrow)
                                            ? "glow-upcoming"
                                            : "",
                                Content = DataProvider.LectureToContent(lecture),
                                ContextMenu = ContextMenuForLecture(lecture)
                            }
                        });
                    }
                }
                break;
            case Error error:
                yield return new GroupBox { Content = error.Message };
                yield break;
        }
    }

    private void LoadMoreEntries(object? o, EventArgs eventArgs)
    {
        DataProvider.RangeMultiplier++;
        _ = UpdateEntries();
    }

    private ContextMenu ContextMenuForLecture(Lecture lecture) => new()
    {
        Items =
        {
            InitContextMenuItem<CourseSeries>(lecture, "Show series"),
            InitContextMenuItem<RoomLectures>(lecture, "Show room")
        }
    };

    private ButtonMenuItem InitContextMenuItem<TProvider>(Lecture lecture, string text) where TProvider : ICalendarDataProvider =>
        new((_, _) => new CalendarForm(InitDataProvider<TProvider>(lecture)).ShowModalAsync(Owner)) { Text = text };

    private static ICalendarDataProvider InitDataProvider<TProvider>(Lecture? lecture = null) where TProvider : ICalendarDataProvider
    {
        var provider = Services.Get<TProvider>();
        provider.LectureReference = lecture;
        return provider;
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.IsKeyUp(Keys.Escape))
        {
            Close();
            e.Handled = true;
        }
        base.OnKeyUp(e);
    }

    protected override void OnClosed(EventArgs e)
    {
        _cancellationTokenSource.Cancel();

        base.OnClosed(e);
    }

}
