#region Usings
using System.ComponentModel.DataAnnotations;
#endregion

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for requesting an AI-generated exam.
    /// </summary>
    public class GenerateExamDto
    {
        [Required]
        public string Subject { get; set; } = string.Empty; // e.g., "Toán"

        [Required]
        [Range(1, 5)] // For Cấp 1
        public int GradeLevel { get; set; } // e.g., 4

        [Required]
        public string Topic { get; set; } = string.Empty; // e.g., "Phép cộng trừ trong phạm vi 100.000"

        [Required]
        [Range(1, 20)]
        public int NumMultipleChoice { get; set; } // Số câu trắc nghiệm

        [Required]
        [Range(0, 5)]
        public int NumEssay { get; set; } // Số câu tự luận

        public string? ExtraInstructions { get; set; } // Các yêu cầu thêm
    }
}