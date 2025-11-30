using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    public class CreateTimetableDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{4}-\d{4}$", ErrorMessage = "AcademicYear must be in 'YYYY-YYYY' format.")]
        public string AcademicYear { get; set; } = string.Empty;

        [Required]
        [Range(1, 2)]
        public int Semester { get; set; }
    }
}