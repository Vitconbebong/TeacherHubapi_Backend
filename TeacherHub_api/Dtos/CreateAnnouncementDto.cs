using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    public class CreateAnnouncementDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Global|ClassRoom|TeacherGroup)$", ErrorMessage = "Scope must be 'Global', 'ClassRoom', or 'TeacherGroup'")]
        public string Scope { get; set; } = string.Empty;

        public string? TargetId { get; set; }
    }
}