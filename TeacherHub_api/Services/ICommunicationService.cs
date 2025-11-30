using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;

namespace TeacherHub.Api.Services
{
    public interface ICommunicationService
    {
        // --- Announcement Methods ---
        Task<(bool IsSuccess, object Data)> CreateAnnouncementAsync(CreateAnnouncementDto dto, string authorId);
        Task<List<Announcement>> GetMyAnnouncementsAsync(string userRole, string userId);
        Task<Announcement?> GetAnnouncementByIdAsync(string id);
        Task<bool> DeleteAnnouncementAsync(string id);
        Task<List<Announcement>> GetAllAnnouncementsAsync();
        Task<ChatMessage> SaveMessageAsync(string senderId, string receiverId, string content, string type = "Text", string? fileUrl = null);
        Task<ChatMessage?> EditMessageAsync(string messageId, string userId, string newContent);
        Task<ChatMessage?> DeleteMessageAsync(string messageId, string userId);
        Task<bool> UpdateWorkScheduleAsync(string id, UpdateWorkScheduleDto dto);
        Task<bool> SaveAttendanceAsync(string id, UpdateAttendanceDto dto);

        // --- WorkSchedule Methods (MỚI) ---
        Task<(bool IsSuccess, object Data)> CreateWorkScheduleAsync(CreateWorkScheduleDto dto, string authorId);
        Task<List<WorkSchedule>> GetMyWorkSchedulesAsync(string userId);
        Task<List<WorkSchedule>> GetAllWorkSchedulesAsync();
        Task<WorkSchedule?> GetWorkScheduleByIdAsync(string id);
        Task<bool> DeleteWorkScheduleAsync(string id);
        Task<bool> UpdateScheduleStatusAsync(string id, string newStatus, string? cancelReason);
        Task<bool> UpdateAnnouncementAsync(string id, string title, string content);


        /// <summary>
        /// Gets the message history between two users.
        /// </summary>
        Task<List<ChatMessage>> GetMessageHistoryAsync(string userOneId, string userTwoId);
    }
}