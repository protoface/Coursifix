using Courser.Common.Models;

namespace Courser.Common.Interfaces;

public interface IDhbwAppApi
{
    public Task<string[]> GetAllCourses();
    public Task<Lecture[]> GetLectures(string course, bool archived = false);
    public Task<Room[]> GetRooms(string site, DateTimeOffset date);
    public Task<RoomOccupancy[]> GetRoomOccupancy(string site, string room, DateTimeOffset start, DateTimeOffset end);
    public Task<Maybe<TResult>> GetSpecificLectureData<TResult>(string course, int lectureId, Func<ApiLecture, TResult> selector) where TResult : notnull;
}
