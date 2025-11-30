#region Usings
using MongoDB.Driver;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    /// <summary>
    /// Implements logic for a Parent fetching their child's profile.
    /// </summary>
    public class MyProfileService : IMyProfileService
    {
        #region Fields

        // We use IUserService because it already has the logic to "join"
        // the Student profile with the Parent User account.
        private readonly IUserService _userService;
        private readonly IMongoCollection<Student> _studentsCollection;

        #endregion

        #region Constructor

        public MyProfileService(IUserService userService, IMongoDatabase database)
        {
            _userService = userService;
            _studentsCollection = database.GetCollection<Student>("Students");
        }

        #endregion

        #region Public Methods

        public async Task<StudentDto?> GetMyStudentProfileAsync(string parentUserId)
        {
            // 1. Find the Student profile using the Parent's User ID
            var studentProfile = await _studentsCollection.Find(s => s.UserId == parentUserId).FirstOrDefaultAsync();

            if (studentProfile == null)
            {
                // This parent account is not linked to any student
                return null;
            }

            // 2. Re-use the existing UserService function to get the full DTO
            // (studentProfile.Id is the Student Profile ID)
            return await _userService.GetStudentByIdAsync(studentProfile.Id);
        }

        #endregion
    }
}