using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    // DTO for ScheduleTarget, used inside CreateWorkScheduleDto
    /// </summary>
    public class ScheduleTargetDto
    {
        [Required]
        // --- ĐÃ SỬA ---
        // Thêm "|ClassRoom" vào Regular Expression
        // để cho phép gán lịch học cho một lớp học.
        [RegularExpression("^(TeacherGroup|Teacher|ClassRoom)$", ErrorMessage = "Type must be 'TeacherGroup', 'Teacher', or 'ClassRoom'")]
        public string Type { get; set; } = string.Empty;

        [Required]
        public string TargetId { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for creating a new WorkSchedule.
    /// </summary>
    public class CreateWorkScheduleDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public bool IsRecurring { get; set; } = false;

        [Required]
        [MinLength(1, ErrorMessage = "At least one target is required.")]
        public List<ScheduleTargetDto> Targets { get; set; } = new List<ScheduleTargetDto>();
    }
}