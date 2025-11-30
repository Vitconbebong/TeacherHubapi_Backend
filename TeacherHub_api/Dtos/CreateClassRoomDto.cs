using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for creating a new ClassRoom.
    /// </summary>
    public class CreateClassRoomDto
    {
        [Required]
        [StringLength(20)]
        public string Name { get; set; } = string.Empty;

        public string GradeBlockId { get; set; } = string.Empty;
    }
}