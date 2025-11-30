using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    public class UpdateAnnouncementDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        // Thường không cho sửa Scope/TargetId để tránh phức tạp, nhưng nếu muốn thì thêm vào
    }
}