using System.Diagnostics;
using Courser.Common.Interfaces;
using Courser.Common.Models;
using Microsoft.Extensions.Options;

namespace Courser.Common.Services;

internal sealed class CalCalendarService : ICalendarService
{
    private CourseConfig CourseConfig => _courseOptions.CurrentValue;
    private List<Lecture> _lectures = [];
    private long _lastCalendarUpdate;
    private bool _forceUpdate;
    private readonly IOptionsMonitor<CourseConfig> _courseOptions;
    private readonly IDhbwAppApi _dhbwApi;

    public CalCalendarService(IOptionsMonitor<CourseConfig> courseOptions, IDhbwAppApi dhbwApi)
    {
        _courseOptions = courseOptions;
        _courseOptions.OnChange(_ => _forceUpdate = true);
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
            if (!_forceUpdate && _lastCalendarUpdate != 0 && Stopwatch.GetElapsedTime(_lastCalendarUpdate) < CourseConfig.UpdateInterval) return new Ok();
            using var client = new HttpClient();

            _lectures = [.. await _dhbwApi.GetLectures(CourseConfig.Course)];

            _lastCalendarUpdate = Stopwatch.GetTimestamp();
            return new Ok();
        }
        catch (Exception ex)
        {
            return new(ex);
        }
    }
}
