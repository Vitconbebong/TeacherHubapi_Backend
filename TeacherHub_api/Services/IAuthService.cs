using TeacherHub.Api.Dtos;

namespace TeacherHub.Api.Services
{
    /// <summary>
    /// Interface for authentication services.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <param name="registerDto">The registration data.</param>
        /// <returns>A tuple (IsSuccess, Message/UserId)</returns>
        Task<(bool IsSuccess, string Data)> RegisterAsync(RegisterDto registerDto);

        /// <summary>
        /// Logs in a user.
        /// </summary>
        /// <param name="loginDto">The login data.</param>
        /// <returns>A tuple (IsSuccess, Message/Token)</returns>
        Task<(bool IsSuccess, string Data)> LoginAsync(LoginDto loginDto);
    }
}