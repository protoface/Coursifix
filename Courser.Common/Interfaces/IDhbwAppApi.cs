using Courser.Common.Models;

namespace Courser.Common.Interfaces;

public interface IDhbwAppApi
{
    public Task<Result<string[]>> GetAllCourses();
    public Task<Result<Lecture[]>> GetLectures(string course, bool archived = false);
    public Task<Result<Lecture[]>> GetAllLectures();
    public Task<Result<Room[]>> GetRooms(string site, DateTimeOffset date);
    public Task<Result<RoomOccupancy[]>> GetRoomOccupancy(string site, string room, DateTimeOffset start, DateTimeOffset end);
    public Task<Maybe<TResult>> GetSpecificLectureData<TResult>(string course, int lectureId, Func<ApiLecture, TResult> selector) where TResult : notnull;
}
