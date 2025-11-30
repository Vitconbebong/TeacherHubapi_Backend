using System.ComponentModel.DataAnnotations;

namespace TeacherHub.Api.Dtos
{
    public class ResetPasswordDto
    {
        // Mật khẩu mới (Tùy chọn, nếu không gửi sẽ dùng mặc định)
        [StringLength(100, MinimumLength = 6)]
        public string? NewPassword { get; set; }
    }
}