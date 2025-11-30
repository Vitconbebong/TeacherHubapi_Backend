#region Usings
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Dtos.AI; // <-- Thêm DTO AI
using TeacherHub.Api.Models; // <-- Thêm Model
#endregion

namespace TeacherHub.Api.Services
{
    public interface IAiService
    {
        /// <summary>
        /// Generates an exam and saves it to history.
        /// </summary>
        /// <returns>A tuple (IsSuccess, AiExamResponseDto/ErrorMessage)</returns>
        Task<(bool IsSuccess, object Data)> GenerateExamAsync(GenerateExamDto dto, string userId);

        /// <summary>
        /// Gets the AI interaction history for a specific user. (MỚI)
        /// </summary>
        Task<List<AiInteraction>> GetMyAiHistoryAsync(string userId);
        Task<(bool IsSuccess, string Data)> GenerateLessonPlanAsync(GenerateLessonPlanDto dto, string userId);
        Task<(bool IsSuccess, string Data)> GenerateChatResponseAsync(ChatAiDto dto);
    }
}