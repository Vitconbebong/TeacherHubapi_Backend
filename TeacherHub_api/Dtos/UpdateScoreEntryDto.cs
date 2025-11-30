#region Usings
using System.ComponentModel.DataAnnotations;
#endregion

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for a Teacher to update an existing score entry.
    /// </summary>
    public class UpdateScoreEntryDto
    {
        [Required]
        public string ScoreType { get; set; } = string.Empty;

        [Range(0, 10)]
        public double? ScoreValue { get; set; }

        public string? Comment { get; set; }

        // Validation: Must provide either a score or a comment
        public bool IsValid() => ScoreValue.HasValue || !string.IsNullOrEmpty(Comment);
    }
}