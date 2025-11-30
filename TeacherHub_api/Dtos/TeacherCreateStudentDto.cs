#region Usings
using System.ComponentModel.DataAnnotations;
#endregion

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for a Teacher to create a new Student in their homeroom class.
    /// (ClassRoomId is implicit)
    /// </summary>
    public class TeacherCreateStudentDto
    {

        [Required]
        public string ClassRoomId { get; set; } = string.Empty;
        // --- Parent's User Account Info ---
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string ParentUsername { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string ParentPassword { get; set; } = string.Empty;

        [Required]
        public string ParentFullName { get; set; } = string.Empty;

        [EmailAddress]
        public string? ParentEmail { get; set; }

        // --- Student's Profile Info ---
        [Required]
        public string StudentFullName { get; set; } = string.Empty;

        public DateTime? StudentDateOfBirth { get; set; }

        public string? StudentCode { get; set; }
    }
}