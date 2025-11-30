using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for creating a new GradeBlock.
    /// </summary>
    public class CreateGradeBlockDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Range(1, 12)] // For elementary school, it's 1-5, but 1-12 is more flexible
        public int Level { get; set; }
    }
}