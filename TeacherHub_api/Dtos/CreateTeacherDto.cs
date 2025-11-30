using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for an Admin to create a new Teacher account and profile.
    /// </summary>
    public class CreateTeacherDto
    {
        // --- User Account Info ---
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        // --- Teacher Profile Info ---
        [Required]
        public string TeacherGroupId { get; set; } = string.Empty; // ID của Tổ

        public List<string> SubjectIds { get; set; } = new List<string>(); // IDs các môn dạy

        public string? Phone { get; set; }
    }
}