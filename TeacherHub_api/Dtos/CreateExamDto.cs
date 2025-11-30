#region Usings
using System.ComponentModel.DataAnnotations;
#endregion

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for creating a new Exam.
    /// This is sent as 'multipart/form-data'.
    /// </summary>
    public class CreateExamDto
    {
        [Required]
        public string SubjectId { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public IFormFile File { get; set; } = null!; // File upload
    }
}