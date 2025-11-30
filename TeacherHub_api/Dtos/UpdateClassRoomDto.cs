using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    /// <summary>
    /// DTO for updating an existing ClassRoom.
    /// </summary>
    public class UpdateClassRoomDto
    {
        [Required]
        [StringLength(20)]
        public string Name { get; set; } = string.Empty;

        // Note: We usually don't allow changing the GradeBlockId of a class.
        // We will add updating the HomeroomTeacherId later.
    }
}