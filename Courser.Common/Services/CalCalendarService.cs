using System.Diagnostics;
using Courser.Common.Interfaces;
using Courser.Common.Models;

namespace Courser.Common.Services;

internal sealed class CalCalendarService : ICalendarService
{
    private List<Lecture> _lectures = [];
    private long _lastCalendarUpdate;
    private bool _forceUpdate;
    private readonly CourseConfig _courseOptions;
    private readonly GeneralConfig _generalConfig;
    private readonly IDhbwAppApi _dhbwApi;

    public CalCalendarService(CourseConfig courseOptions, GeneralConfig generalConfig, IDhbwAppApi dhbwApi)
    {
        _courseOptions = courseOptions;
        _generalConfig = generalConfig;
        _courseOptions.OnChange(e => e.Course, _ => _forceUpdate = true);
        _dhbwApi = dhbwApi;
    }


    public Task<Maybe<Lecture>> GetNextEndingLectureAsync()
    {
        var now = DateTime.UtcNow;
        return GetCalendarEvent(e => e.End > now);
    }

    public async Task<Maybe<Lecture[]>> GetLecturesInAsync(DateTimeOffset start, DateTimeOffset end, int maxLectures = 10, bool hasToIncludeLectureEnd = false)
    {
        try
        {
            if (await UpdateCalendarDataAsync() is Error updateError) return updateError;
            return _lectures
                .Where(hasToIncludeLectureEnd
                    ? e => e.Start >= start && e.Start <= end
                    : e => e.Start >= start && e.Start <= end && e.End <= end)
                .Take(maxLectures).ToArray();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return new Error(ex);
        }
    }

    public async Task<Maybe<Lecture[]>> GetLecturesMatchingAsync(Func<Lecture, bool> predicate)
    {
        try
        {
            if (await UpdateCalendarDataAsync() is Error updateError) return updateError;
            return _lectures.Where(predicate).ToArray();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            return new Error(ex);
        }
    }

    private async Task<Maybe<Lecture>> GetCalendarEvent(Func<Lecture, bool> match)
    {
        if (await UpdateCalendarDataAsync() is Error updateError) return updateError;
        return _lectures.FirstOrDefault(match);
    }

    private async Task<Result> UpdateCalendarDataAsync()
    {
        try
        {
            if (!_forceUpdate && _lastCalendarUpdate != 0 && Stopwatch.GetElapsedTime(_lastCalendarUpdate) < _generalConfig.DataCacheTimeout) return new Ok();

            switch (await _dhbwApi.GetLectures(_courseOptions.Course))
            {
                case Lecture[] lectures:
                    _lectures = [.. lectures];
                    _lastCalendarUpdate = Stopwatch.GetTimestamp();
                    break;
                case Error error:
                    return error;
            }
        }
        catch (Exception ex)
        {
            return new(ex);
        }

        return new Ok();
    }
}