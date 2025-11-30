#region Usings
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    /// <summary>
    /// Interface for services related to a Teacher's own class.
    /// </summary>
    public interface IMyClassService
    {
        // --- View Methods ---
        Task<ClassRoom?> GetMyHomeroomClassAsync(string teacherUserId);
        Task<List<StudentDto>> GetStudentsInMyClassAsync(string classRoomId);

        // --- CRUD Methods (MỚI) ---
        Task<(bool IsSuccess, object Data)> AddStudentToMyClassAsync(TeacherCreateStudentDto dto, string classRoomId);
        Task<(bool IsSuccess, string Message)> UpdateStudentInMyClassAsync(string studentId, TeacherUpdateStudentDto dto, string classRoomId);
        Task<(bool IsSuccess, string Message)> RemoveStudentFromMyClassAsync(string studentId, string classRoomId);
        Task<(bool IsSuccess, string Message)> ResetStudentPasswordAsync(string studentId, string classRoomId, string? newPassword);
    }
}