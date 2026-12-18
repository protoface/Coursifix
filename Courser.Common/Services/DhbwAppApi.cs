using System.Net.Http.Json;
using Courser.Common.Interfaces;
using Courser.Common.Models;

namespace Courser.Common.Services;

internal sealed class DhbwAppApi : IDhbwAppApi
{
    private readonly HttpClient _client;

    public DhbwAppApi(HttpClient client)
    {
        _client = client;
        _client.BaseAddress = new("https://api.dhbw.app");
    }

    public async Task<string[]> GetAllCourses() => await _client.GetFromJsonAsync<string[]>("/courses") ?? [];

    public async Task<Lecture[]> GetLectures(string course, bool archived = false)
    {
        var lectures = await GetLecturesInternal(course, archived);
        if (lectures is not { Length: > 0 }) return [];
        return
        [
            .. lectures.Select(e => new Lecture
            {
                Id = e.Id,
                Name = e.Name,
                End = e.EndTime,
                Start = e.StartTime,
                Rooms = e.Rooms,
                Course = e.Course
            })
        ];
    }

    private async Task<ApiLecture[]?> GetLecturesInternal(string course, bool archived) => await _client.GetFromJsonAsync($"/rapla/lectures/{course}?archived={archived}", JsonDefinitions.Default.ApiLectureArray);

    public async Task<Room[]> GetRooms(string site, DateTimeOffset date)
    {
        var response = await _client.GetFromJsonAsync($"/rapla/{site}/rooms?date={date:MM-dd-yyyy}", JsonDefinitions.Default.RoomApiResponse);
        return response is null ? [] : response.Rooms;
    }

    public async Task<RoomOccupancy[]> GetRoomOccupancy(string site, string room, DateTimeOffset start, DateTimeOffset end)
    {
        var tasks = Enumerable.Range(0, (end - start).Days).Select(i => Task.Run(async () =>
        {
            var date = start.AddDays(i);
            var rooms = await GetRooms(site, date);
            var roomInfo = rooms.FirstOrDefault(r => r.Name == room);
            return roomInfo is null ? [] : roomInfo.Occupancies;
        }));
        var responses = await Task.WhenAll(tasks);
        return [.. responses.SelectMany(e => e)];
    }

    public async Task<Maybe<TResult>> GetSpecificLectureData<TResult>(string course, int lectureId, Func<ApiLecture, TResult> selector) where TResult : notnull
    {
        var lectures = await GetLecturesInternal(course, true);
        var lecture = lectures?.FirstOrDefault(e => e.Id == lectureId);
        return lecture is null ? Maybe<TResult>.Empty : selector(lecture);
    }
}
