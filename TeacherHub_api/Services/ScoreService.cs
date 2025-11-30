#region Usings
using MongoDB.Driver;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    public class ScoreService : IScoreService
    {
        #region Fields

        private readonly IMongoCollection<ScoreEntry> _scoresCollection;
        private readonly IMongoCollection<Student> _studentsCollection;
        // We need other services to validate IDs
        private readonly ISchoolService _schoolService;
        private readonly IUserService _userService;

        #endregion

        #region Constructor

        public ScoreService(IMongoDatabase database, ISchoolService schoolService, IUserService userService)
        {
            _scoresCollection = database.GetCollection<ScoreEntry>("Scores");
            _studentsCollection = database.GetCollection<Student>("Students");
            _schoolService = schoolService;
            _userService = userService;
        }

        #endregion

        #region Public Methods

        public async Task<(bool IsSuccess, object Data)> CreateScoreEntryAsync(CreateScoreEntryDto dto, string teacherId)
        {
            // --- Step 1: Validate IDs ---
            if (await _userService.GetStudentByIdAsync(dto.StudentId) == null)
            {
                return (false, "StudentId not found.");
            }
            if (await _schoolService.GetSubjectByIdAsync(dto.SubjectId) == null)
            {
                return (false, "SubjectId not found.");
            }

            // --- Step 2: Create Entry ---
            var newEntry = new ScoreEntry
            {
                StudentId = dto.StudentId,
                SubjectId = dto.SubjectId,
                TeacherId = teacherId, // The logged-in teacher's profile ID
                ScoreType = dto.ScoreType,
                ScoreValue = dto.ScoreValue,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _scoresCollection.InsertOneAsync(newEntry);
            return (true, newEntry);
        }

        public async Task<(bool IsSuccess, string Message)> UpdateScoreEntryAsync(string scoreEntryId, UpdateScoreEntryDto dto, string teacherId)
        {
            // 1. Find the score
            var entry = await GetScoreEntryByIdAsync(scoreEntryId);
            if (entry == null)
            {
                return (false, "Score entry not found.");
            }

            // 2. (Optional) Check if the teacher is authorized to edit this
            // For now, we allow any teacher to edit any score
            // A stricter rule: if (entry.TeacherId != teacherId) return (false, "You did not create this entry.");

            // 3. Update
            var update = Builders<ScoreEntry>.Update
                .Set(s => s.ScoreType, dto.ScoreType)
                .Set(s => s.ScoreValue, dto.ScoreValue)
                .Set(s => s.Comment, dto.Comment)
                .Set(s => s.UpdatedAt, DateTime.UtcNow);

            var result = await _scoresCollection.UpdateOneAsync(s => s.Id == scoreEntryId, update);

            return (true, "Update successful.");
        }

        public async Task<(bool IsSuccess, string Message)> DeleteScoreEntryAsync(string scoreEntryId, string teacherId)
        {
            // 1. Find the score
            var entry = await GetScoreEntryByIdAsync(scoreEntryId);
            if (entry == null)
            {
                return (false, "Score entry not found.");
            }

            // 2. (Optional) Check authorization
            // if (entry.TeacherId != teacherId) return (false, "You did not create this entry.");

            // 3. Delete
            var result = await _scoresCollection.DeleteOneAsync(s => s.Id == scoreEntryId);
            return (true, "Delete successful.");
        }

        public async Task<ScoreEntry?> GetScoreEntryByIdAsync(string scoreEntryId)
        {
            return await _scoresCollection.Find(s => s.Id == scoreEntryId).FirstOrDefaultAsync();
        }

        public async Task<List<ScoreEntry>> GetScoresForStudentAsync(string studentId)
        {
            return await _scoresCollection.Find(s => s.StudentId == studentId)
                .SortByDescending(s => s.UpdatedAt)
                .ToListAsync();
        }

        public async Task<List<ScoreEntry>> GetScoresForClassAsync(string classRoomId)
        {
            // 1. Get all student IDs in that class
            var studentsInClass = await _studentsCollection.Find(s => s.ClassRoomId == classRoomId)
                                                          .Project(s => s.Id) // Only get the IDs
                                                          .ToListAsync();

            // 2. Find all scores where studentId is in that list
            var filter = Builders<ScoreEntry>.Filter.In(s => s.StudentId, studentsInClass);

            return await _scoresCollection.Find(filter)
                .SortByDescending(s => s.UpdatedAt)
                .ToListAsync();
        }

        #endregion
    }
}