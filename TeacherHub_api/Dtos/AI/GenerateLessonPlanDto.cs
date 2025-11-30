#region Usings
using System.ComponentModel.DataAnnotations;
#endregion

namespace TeacherHub.Api.Dtos.AI
{
    /// <summary>
    /// DTO for requesting an AI-generated lesson plan.
    /// </summary>
    public class GenerateLessonPlanDto
    {
        [Required]
        public string Subject { get; set; } = string.Empty; // e.g., "Tiếng Việt"

        [Required]
        [Range(1, 5)]
        public int GradeLevel { get; set; } // e.g., 2

        [Required]
        public string LessonTitle { get; set; } = string.Empty; // e.g., "Bài 2: Đã
                                                                //bát cơm"

        [Required]
        public string TemplateStandard { get; set; } = "Bắc Ninh"; // Yêu cầu của bạn

        public string? ExtraInstructions { get; set; } // Các yêu cầu thêm
    }
}