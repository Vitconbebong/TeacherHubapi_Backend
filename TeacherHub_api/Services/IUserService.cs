using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;

namespace TeacherHub.Api.Services
{
    /// <summary>
    /// Interface for managing user-related data (Teachers, Students).
    /// </summary>
    public interface IUserService
    {
        // --- Teacher Methods ---
        Task<(bool IsSuccess, object Data)> CreateTeacherAsync(CreateTeacherDto dto);
        Task<List<TeacherDto>> GetTeachersAsync();
        Task<TeacherDto?> GetTeacherByIdAsync(string id);
        Task<(bool IsSuccess, string Message)> UpdateTeacherAsync(string id, UpdateTeacherDto dto);
        Task<(bool IsSuccess, string Message)> DeleteTeacherAsync(string id);
        Task<TeacherDto?> GetTeacherByUserIdAsync(string userId);

        // --- Student Methods ---
        Task<(bool IsSuccess, object Data)> CreateStudentAsync(CreateStudentDto dto);
        Task<List<StudentDto>> GetStudentsAsync(string? classRoomId);
        Task<StudentDto?> GetStudentByIdAsync(string id);
        Task<(bool IsSuccess, string Message)> UpdateStudentAsync(string id, UpdateStudentDto dto);
        Task<(bool IsSuccess, string Message)> DeleteStudentAsync(string id);

        Task<User?> GetUserByIdAsync(string id);
        Task<Student?> GetStudentByUserIdAsync(string userId);
        Task<bool> ResetPasswordAsync(string userId, string newPassword);
        Task<bool> CheckPasswordAsync(string userId, string password);
    }
}