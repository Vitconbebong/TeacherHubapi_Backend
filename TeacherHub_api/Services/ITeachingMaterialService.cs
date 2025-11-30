#region Usings
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    public interface ITeachingMaterialService
    {
        /// <summary>
        /// Creates a new lesson plan, including saving the file.
        /// </summary>
        Task<(bool IsSuccess, object Data)> CreateLessonPlanAsync(CreateLessonPlanDto dto, string teacherId);

        /// <summary>
        /// Gets all lesson plans created by a specific teacher.
        /// </summary>
        Task<List<LessonPlan>> GetMyLessonPlansAsync(string teacherId);

        /// <summary>
        /// Gets a lesson plan by its ID.
        /// </summary>
        Task<LessonPlan?> GetLessonPlanByIdAsync(string id);

        /// <summary>
        /// Deletes a lesson plan and its associated file.
        /// </summary>
        Task<(bool IsSuccess, string Message)> DeleteLessonPlanAsync(string id, string teacherId);

        // --- Exam Methods (MỚI) ---
        Task<(bool IsSuccess, object Data)> CreateExamAsync(CreateExamDto dto, string teacherId);
        Task<List<Exam>> GetMyExamsAsync(string teacherId);
        Task<Exam?> GetExamByIdAsync(string id);
        Task<(bool IsSuccess, string Message)> DeleteExamAsync(string id, string teacherId);
    }
}