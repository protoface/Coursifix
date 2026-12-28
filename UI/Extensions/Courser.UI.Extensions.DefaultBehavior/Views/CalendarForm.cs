using System.Globalization;
using Courser.Common.Models;
using Courser.UI.Common;
using Courser.UI.Common.Utils;
using Courser.UI.Extensions.DefaultBehavior.Interfaces;
using Eto.Drawing;
using Eto.Forms;

namespace Courser.UI.Extensions.DefaultBehavior.Views;

public class CalendarForm : Dialog
{
    private readonly IEnumerable<ICalendarFormItemContextMenuProvider> _contextMenuProviders;
    private static readonly Font HeaderFont = Fonts.Monospace(10);
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private ICalendarDataProvider DataProvider { get; }

    private StackLayout LectureStack => field ??= new()
    {
        HorizontalContentAlignment = HorizontalAlignment.Stretch
    };

    private Scrollable LectureScrollContainer => field ??= new()
    {
        Style = "no-horizontal",
        Content = LectureStack
    };

    public CalendarForm(ICalendarDataProvider dataProvider, IEnumerable<ICalendarFormItemContextMenuProvider> contextMenuProviders)
    {
        _contextMenuProviders = contextMenuProviders;
        DataProvider = dataProvider;
        Title = DataProvider.WindowTitle;

        Resizable = true;
        ShowInTaskbar = true;

        Size = new(250, 400);
        Content = new TableLayout(
            TableRow.Scaled(LectureScrollContainer),
            new Button(LoadMoreEntries) { Text = "Load more" }
        ) { Padding = new(0, 5, 0, 0) };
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

        UIThread.Invoke(() =>
        {
            LectureStack.SuspendLayout();
            LectureStack.Items.Clear();
            foreach (var item in lectureStack)
                LectureStack.Items.Add(item);
            LectureStack.ResumeLayout();
        });
    }


    private async IAsyncEnumerable<StackLayoutItem> GetLectureStack(DateTimeOffset now, DateTime tomorrow)
    {
        switch (await DataProvider.GetDataByDays())
        {
            case IEnumerable<IGrouping<DateTime, Lecture>> lectureDays:
                foreach (var day in lectureDays)
                {
                    yield return UIThread.Get(() => new Panel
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
                        yield return UIThread.Get(() => new Panel()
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
                yield return UIThread.Get(() => new GroupBox { Content = error.ToString() });
                yield break;
        }
    }

    private void LoadMoreEntries(object? o, EventArgs eventArgs)
    {
        DataProvider.RangeMultiplier++;
        _ = UpdateEntries();
    }

    // TODO: Decouple
    private ContextMenu ContextMenuForLecture(Lecture lecture)
    {
        ContextMenu contextMenu = new();
        foreach (var contextMenuProvider in _contextMenuProviders)
        {
            contextMenuProvider.ExtendContextMenu(this, contextMenu, lecture);
        }

        return contextMenu;
    }

    public static CalendarForm FromProvider<TProvider>(CalendarForm parentForm, TProvider? provider = null, Action<TProvider>? configureProvider = null)
        where TProvider : class, ICalendarDataProvider
    {
        provider ??= Application.Instance.Services.GetRequiredService<TProvider>();
        configureProvider?.Invoke(provider);
        return new(provider, parentForm._contextMenuProviders);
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