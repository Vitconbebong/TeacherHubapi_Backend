using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for an Admin to update a Teacher's profile.
    /// (Does not update login info).
    /// </summary>
    public class UpdateTeacherDto
    {
        [Required]
        public string TeacherGroupId { get; set; } = string.Empty;

        public List<string> SubjectIds { get; set; } = new List<string>();

        public string? Phone { get; set; }

        // Admin might also need to update FullName/Email on the User account
        [Required]
        public string FullName { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }
    }
}