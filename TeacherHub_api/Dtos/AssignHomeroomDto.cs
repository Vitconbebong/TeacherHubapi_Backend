using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for assigning a Homeroom Teacher to a ClassRoom.
    /// </summary>
    public class AssignHomeroomDto
    {
        [Required]
        // This is the Teacher Profile ID (from the 'Teachers' collection)
        public string TeacherId { get; set; } = string.Empty;
    }
}