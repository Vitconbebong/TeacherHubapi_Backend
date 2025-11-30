using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for creating a new Subject.
    /// </summary>
    public class CreateSubjectDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Code { get; set; } = string.Empty;

        [Required]
        // Validates that the type is either "Main" or "Secondary"
        [RegularExpression("^(Main|Secondary)$", ErrorMessage = "Type must be 'Main' or 'Secondary'")]
        public string Type { get; set; } = "Secondary";

        [Required]
        [Range(1, 10)]
        public int LessonsPerWeek { get; set; }

    }
}