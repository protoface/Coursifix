using System.Text.Json.Serialization;

namespace Courser.Common.Models;

public class RoomApiResponse
{
    [JsonPropertyName("site")]
    public required string Site { get; init; }
    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }
    
    [JsonPropertyName("stats")]
    public required RoomStats Stats { get; init; }
    
    [JsonPropertyName("rooms")]
    public required Room[] Rooms { get; init; }

    public class RoomStats
    {
        [JsonPropertyName("total")]
        public required int Total { get; init; }
        [JsonPropertyName("free")]
        public required int Free { get; init; }
        [JsonPropertyName("occupied")]
        public required int Occupied { get; init; }
    }
}

public class Room
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }
    [JsonPropertyName("status")]
    public required RoomStatus Status { get; init; }
    [JsonPropertyName("occupancies")]
    public required RoomOccupancy[] Occupancies { get; init; }
}

public class RoomOccupancy
{
    [JsonPropertyName("startTime")]
    public required DateTimeOffset StartTime { get; init; }
    [JsonPropertyName("endTime")]
    public required DateTimeOffset EndTime { get; init; }
    [JsonPropertyName("isPublic")]
    public required bool IsPublic { get; init; }
    [JsonPropertyName("lectureName")]
    public required string LectureName { get; init; }
    [JsonPropertyName("courseName")]
    public required string CourseName { get; init; }
}

public enum RoomStatus
{
    [JsonStringEnumMemberName("free")]
    Free,
    [JsonStringEnumMemberName("occupied")]
    Occupied
}
