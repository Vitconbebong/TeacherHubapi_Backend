#region Usings
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    public interface ITimetableService
    {
        #region Admin Functions
        Task<Timetable> CreateTimetableAsync(CreateTimetableDto dto);
        Task<Timetable?> GetTimetableByIdAsync(string id);
        Task<List<Timetable>> GetAllTimetablesAsync();
        Task<(bool IsSuccess, string Message)> GenerateTimetableDataAsync(string timetableId);
        Task<bool> PublishTimetableAsync(string id, bool isPublished);
        #endregion

        #region View Functions
        Task<List<LessonSlot>> GetTimetableForClassAsync(string timetableId, string classRoomId);
        Task<List<LessonSlot>> GetTimetableForTeacherAsync(string timetableId, string teacherId);
        #endregion
    }
}