namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO representing a full Student profile (combined Student + Parent User info).
    /// </summary>
    public class StudentDto
    {
        // --- From Student Profile ---
        public string Id { get; set; } = string.Empty; // Student Profile ID
        public string ClassRoomId { get; set; } = string.Empty;
        public string StudentFullName { get; set; } = string.Empty;
        public DateTime? StudentDateOfBirth { get; set; }
        public string? StudentCode { get; set; }

        // --- From Parent User Account ---
        public string UserId { get; set; } = string.Empty; // Parent User ID
        public string ParentUsername { get; set; } = string.Empty;
        public string ParentFullName { get; set; } = string.Empty;
        public string? ParentEmail { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}