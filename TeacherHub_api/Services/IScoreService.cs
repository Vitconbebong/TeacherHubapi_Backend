#region Usings
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    public interface IScoreService
    {
        Task<(bool IsSuccess, object Data)> CreateScoreEntryAsync(CreateScoreEntryDto dto, string teacherId);
        Task<(bool IsSuccess, string Message)> UpdateScoreEntryAsync(string scoreEntryId, UpdateScoreEntryDto dto, string teacherId);
        Task<(bool IsSuccess, string Message)> DeleteScoreEntryAsync(string scoreEntryId, string teacherId);
        Task<ScoreEntry?> GetScoreEntryByIdAsync(string scoreEntryId);

        /// <summary>
        /// Gets all scores for a specific student.
        /// </summary>
        Task<List<ScoreEntry>> GetScoresForStudentAsync(string studentId);

        /// <summary>
        /// Gets all scores for a specific class (for GVCN).
        /// </summary>
        Task<List<ScoreEntry>> GetScoresForClassAsync(string classRoomId);
    }
}