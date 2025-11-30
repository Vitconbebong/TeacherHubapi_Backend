namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO representing a full Teacher profile (combined User + Teacher info).
    /// </summary>
    public class TeacherDto
    {
        // --- From Teacher Profile ---
        public string Id { get; set; } = string.Empty; // This is the Teacher Profile ID
        public string TeacherGroupId { get; set; } = string.Empty;
        public List<string> SubjectIds { get; set; } = new List<string>();
        public string? Phone { get; set; }

        // --- From User Account ---
        public string UserId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}