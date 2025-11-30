using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    public class UpdateWorkScheduleDto
    {
        [StringLength(200)]
        public string? Title { get; set; }
        public string? Content { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}