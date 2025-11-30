using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TeacherHub.Api.Models
{
    /// <summary>
    /// Represents a target for a work schedule (e.g., a specific teacher or a whole group).
    /// This is an embedded document, not a separate collection.
    /// </summary>
    public class ScheduleTarget
    {
        /// <summary>
        /// Type of target: "TeacherGroup" or "Teacher".
        /// </summary>
        [BsonElement("type")]
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// The MongoDB ObjectId of the target (TeacherGroupId or TeacherId).
        /// </summary>
        [BsonElement("targetId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string TargetId { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents a Work Schedule item (e.g., a meeting).
    /// </summary>
    public class WorkSchedule
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonElement("title")]
        public string Title { get; set; } = string.Empty;

        [BsonElement("content")]
        public string Content { get; set; } = string.Empty;

        [BsonElement("startTime")]
        public DateTime StartTime { get; set; }

        [BsonElement("endTime")]
        public DateTime EndTime { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("isRecurring")]
        public bool IsRecurring { get; set; } = false; // Có lặp lại hàng tuần không?

        [BsonElement("status")]
        public string Status { get; set; } = "Scheduled"; // "Scheduled", "Completed", "Canceled"

        [BsonElement("cancelReason")]
        public string? CancelReason { get; set; } // Lý do hủy (nếu có)

        /// <summary>
        /// The MongoDB ObjectId of the User (Admin) who created this.
        /// </summary>
        [BsonElement("authorId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string AuthorId { get; set; } = string.Empty;

        /// <summary>
        /// List of targets (who is this schedule for).
        /// </summary>
        [BsonElement("targets")]
        public List<ScheduleTarget> Targets { get; set; } = new List<ScheduleTarget>();
        [BsonElement("lessonLog")]
        public string? LessonLog { get; set; } // Nhật ký buổi học

        [BsonElement("attendance")]
        public List<AttendanceRecord> Attendance { get; set; } = new List<AttendanceRecord>();
    }

    public class AttendanceRecord
    {
        [BsonElement("studentId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string StudentId { get; set; } = string.Empty;

        [BsonElement("isPresent")]
        public bool IsPresent { get; set; } = true;

        [BsonElement("note")]
        public string? Note { get; set; } // Ghi chú (ví dụ: Đi muộn, Về sớm)
    }
}