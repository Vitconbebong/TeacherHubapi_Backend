#region Usings
using System.ComponentModel.DataAnnotations;
#endregion

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for a Teacher to update a Student in their homeroom class.
    /// (A teacher cannot move a student to another class).
    /// </summary>
    public class TeacherUpdateStudentDto
    {
        // --- Parent's Info (from User) ---
        [Required]
        public string ParentFullName { get; set; } = string.Empty;

        [EmailAddress]
        public string? ParentEmail { get; set; }

        // --- Student's Info (from Student) ---
        [Required]
        public string StudentFullName { get; set; } = string.Empty;

        public DateTime? StudentDateOfBirth { get; set; }

        public string? StudentCode { get; set; }
    }
}