#region Usings
using TeacherHub.Api.Dtos;
#endregion

namespace TeacherHub.Api.Services
{
    /// <summary>
    /// Interface for services related to the logged-in Parent (Student role).
    /// </summary>
    public interface IMyProfileService
    {
        /// <summary>
        /// Gets the Student Profile (the child) linked to the logged-in Parent (User).
        /// </summary>
        /// <param name="parentUserId">The User ID of the logged-in parent.</param>
        /// <returns>The StudentDTO or null.</returns>
        Task<StudentDto?> GetMyStudentProfileAsync(string parentUserId);
    }
}