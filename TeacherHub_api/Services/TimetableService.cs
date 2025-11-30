#region Usings
using MongoDB.Driver;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    public class TimetableService : ITimetableService
    {
        #region Fields

        private readonly IMongoCollection<Timetable> _timetablesCollection;
        private readonly IMongoCollection<LessonSlot> _lessonSlotsCollection;

        // We need all other services and collections for the algorithm
        private readonly ISchoolService _schoolService;
        private readonly IUserService _userService;
        private readonly IMongoCollection<Teacher> _teachersCollection;
        private readonly IMongoCollection<ClassRoom> _classRoomsCollection;
        private readonly IMongoCollection<Subject> _subjectsCollection;

        #endregion

        #region Constructor

        public TimetableService(IMongoDatabase database, ISchoolService schoolService, IUserService userService)
        {
            _timetablesCollection = database.GetCollection<Timetable>("Timetables");
            _lessonSlotsCollection = database.GetCollection<LessonSlot>("LessonSlots");
            _schoolService = schoolService;
            _userService = userService;

            // Get collections directly for bulk reading
            _teachersCollection = database.GetCollection<Teacher>("Teachers");
            _classRoomsCollection = database.GetCollection<ClassRoom>("ClassRooms");
            _subjectsCollection = database.GetCollection<Subject>("Subjects");
        }

        #endregion

        #region Admin Functions

        public async Task<Timetable> CreateTimetableAsync(CreateTimetableDto dto)
        {
            var newTimetable = new Timetable
            {
                Name = dto.Name,
                AcademicYear = dto.AcademicYear,
                Semester = dto.Semester,
                IsPublished = false
            };
            await _timetablesCollection.InsertOneAsync(newTimetable);
            return newTimetable;
        }

        public async Task<Timetable?> GetTimetableByIdAsync(string id)
        {
            return await _timetablesCollection.Find(t => t.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Timetable>> GetAllTimetablesAsync()
        {
            return await _timetablesCollection.Find(_ => true)
                .SortByDescending(t => t.CreatedAt).ToListAsync();
        }

        public async Task<bool> PublishTimetableAsync(string id, bool isPublished)
        {
            var update = Builders<Timetable>.Update.Set(t => t.IsPublished, isPublished);
            var result = await _timetablesCollection.UpdateOneAsync(t => t.Id == id, update);
            return result.IsAcknowledged && result.ModifiedCount > 0;
        }

        public async Task<(bool IsSuccess, string Message)> GenerateTimetableDataAsync(string timetableId)
        {
            // --- This is the complex algorithm ---
            // It's a placeholder. Building a real one is a massive task.
            // WARNING: This is a placeholder and NOT a real algorithm.

            // 1. Delete old data for this timetableId
            await _lessonSlotsCollection.DeleteManyAsync(l => l.TimetableId == timetableId);

            // 2. Fetch all required data
            var allTeachers = await _teachersCollection.Find(_ => true).ToListAsync();
            var allClassRooms = await _classRoomsCollection.Find(_ => true).ToListAsync();
            var allSubjects = await _subjectsCollection.Find(_ => true).ToListAsync();

            // 3. (Placeholder) Create a simple, sample lesson
            var firstClass = allClassRooms.FirstOrDefault();
            var firstTeacher = allTeachers.FirstOrDefault();
            var mathSubject = allSubjects.FirstOrDefault(s => s.Code.ToUpper() == "TOAN"); // Giả sử có môn Toán

            if (firstClass == null || firstTeacher == null || mathSubject == null)
            {
                return (false, "Not enough data (class, teacher, or TOAN subject) to generate sample.");
            }

            var sampleLesson = new LessonSlot
            {
                TimetableId = timetableId,
                DayOfWeek = 2, // Monday
                LessonNumber = 1, // Tiết 1
                ClassRoomId = firstClass.Id,
                SubjectId = mathSubject.Id,
                TeacherId = firstTeacher.Id // Cần logic phức tạp hơn
            };

            await _lessonSlotsCollection.InsertOneAsync(sampleLesson);

            // 4. Return success
            // In a real app, this function would loop and create thousands of LessonSlots
            return (true, "Successfully generated placeholder timetable.");
        }

        #endregion

        #region View Functions

        public async Task<List<LessonSlot>> GetTimetableForClassAsync(string timetableId, string classRoomId)
        {
            var filter = Builders<LessonSlot>.Filter.Eq(l => l.TimetableId, timetableId) &
                         Builders<LessonSlot>.Filter.Eq(l => l.ClassRoomId, classRoomId);

            return await _lessonSlotsCollection.Find(filter)
                .SortBy(l => l.DayOfWeek).ThenBy(l => l.LessonNumber)
                .ToListAsync();
        }

        public async Task<List<LessonSlot>> GetTimetableForTeacherAsync(string timetableId, string teacherId)
        {
            // 'teacherId' here is the Teacher Profile ID
            var filter = Builders<LessonSlot>.Filter.Eq(l => l.TimetableId, timetableId) &
                         Builders<LessonSlot>.Filter.Eq(l => l.TeacherId, teacherId);

            return await _lessonSlotsCollection.Find(filter)
                .SortBy(l => l.DayOfWeek).ThenBy(l => l.LessonNumber)
                .ToListAsync();
        }

        #endregion
    }
}