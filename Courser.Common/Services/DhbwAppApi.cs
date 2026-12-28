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

    public async Task<Result<string[]>> GetAllCourses() => await _client.GetFromJsonAsync<string[]>("/courses") ?? [];

    public async Task<Result<Lecture[]>> GetLectures(string course, bool archived = false)
    {
        return await Catch(() => GetLecturesInternal(course, archived)) switch
        {
            ApiLecture[] lectures => lectures.Select(ApiLectureToLecture).ToArray(),
            Error error => error,
            null => Array.Empty<Lecture>()
        };
    }

    public async Task<Result<Lecture[]>> GetAllLectures()
    {
        return await Catch(() => _client.GetFromJsonAsync($"/rapla/MA/lectures?archived=false", JsonDefinitions.Default.ApiLectureArray)) switch {
            ApiLecture[] lectures => lectures.Select(ApiLectureToLecture).ToArray(),
            Error error => error,
            _ => Array.Empty<Lecture>()
        };
    }
    
    private static Lecture ApiLectureToLecture(ApiLecture e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        End = e.EndTime,
        Start = e.StartTime,
        Rooms = e.Rooms,
        Course = e.Course
    };
    

    private async Task<ApiLecture[]?> GetLecturesInternal(string course, bool archived) => await _client.GetFromJsonAsync($"/rapla/lectures/{course}?archived={archived}", JsonDefinitions.Default.ApiLectureArray);

    public async Task<Result<Room[]>> GetRooms(string site, DateTimeOffset date)
    {
        return await Catch(() => _client.GetFromJsonAsync($"/rapla/{site}/rooms?date={date:MM-dd-yyyy}", JsonDefinitions.Default.RoomApiResponse)) switch
        {
            RoomApiResponse response => response.Rooms,
            Error error => error,
            _ => Array.Empty<Room>()
        };
    }

    public async Task<Result<RoomOccupancy[]>> GetRoomOccupancy(string site, string room, DateTimeOffset start, DateTimeOffset end)
    {
        var tasks = Enumerable.Range(0, (end - start).Days).Select(i => Task.Run(async () =>
        {
            var date = start.AddDays(i);
            var rooms = await GetRooms(site, date) switch{ 
                Room[] roomArray => roomArray,
                _ => []
            };
            var roomInfo = rooms.FirstOrDefault(r => r.Name == room);
            return roomInfo is null ? [] : roomInfo.Occupancies;
        }));
        var responses = await Task.WhenAll(tasks);
        return responses.SelectMany(e => e).ToArray();
    }

    public async Task<Maybe<TResult>> GetSpecificLectureData<TResult>(string course, int lectureId, Func<ApiLecture, TResult> selector) where TResult : notnull
    {
        var lectures = await GetLecturesInternal(course, true);
        var lecture = lectures?.FirstOrDefault(e => e.Id == lectureId);
        return lecture is null ? Maybe<TResult>.Empty : selector(lecture);
    }
}
