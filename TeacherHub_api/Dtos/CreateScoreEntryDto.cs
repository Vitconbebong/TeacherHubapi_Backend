#region Usings
using System.ComponentModel.DataAnnotations;
#endregion

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for a Teacher to create a new score entry.
    /// </summary>
    public class CreateScoreEntryDto
    {
        [Required]
        public string StudentId { get; set; } = string.Empty;

        [Required]
        public string SubjectId { get; set; } = string.Empty;

        [Required]
        public string ScoreType { get; set; } = string.Empty;

        [Range(0, 10)]
        public double? ScoreValue { get; set; }

        public string? Comment { get; set; }

        // Validation: Must provide either a score or a comment
        public bool IsValid() => ScoreValue.HasValue || !string.IsNullOrEmpty(Comment);
    }
}