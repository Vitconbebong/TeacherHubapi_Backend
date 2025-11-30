using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for an Admin to update a Student profile and Parent account.
    /// </summary>
    public class UpdateStudentDto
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

        [Required]
        public string ClassRoomId { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
    }
}