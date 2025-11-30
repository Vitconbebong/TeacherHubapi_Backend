#region Usings
using MongoDB.Driver;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    public class TeachingMaterialService : ITeachingMaterialService
    {
        #region Fields

        private readonly IMongoCollection<LessonPlan> _lessonPlansCollection;
        private readonly IMongoCollection<Exam> _examsCollection;
        private readonly ISchoolService _schoolService;
        private readonly string _uploadPath; // Đường dẫn thư mục "wwwroot/uploads"

        #endregion

        #region Constructor

        public TeachingMaterialService(IMongoDatabase database, ISchoolService schoolService, IWebHostEnvironment env)
        {
            _lessonPlansCollection = database.GetCollection<LessonPlan>("LessonPlans");
            _examsCollection = database.GetCollection<Exam>("Exams");
            _schoolService = schoolService;

            // Defines the path to "wwwroot/uploads"
            _uploadPath = Path.Combine(env.WebRootPath, "uploads");
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        #endregion

        #region Public Methods

        public async Task<(bool IsSuccess, object Data)> CreateLessonPlanAsync(CreateLessonPlanDto dto, string teacherId)
        {
            // --- Step 1: Validate IDs ---
            if (await _schoolService.GetSubjectByIdAsync(dto.SubjectId) == null)
            {
                return (false, "SubjectId not found.");
            }

            // --- Step 2: Save the File ---
            if (dto.File == null || dto.File.Length == 0)
            {
                return (false, "File is missing.");
            }

            // Create a unique file name to prevent conflicts
            var extension = Path.GetExtension(dto.File.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(_uploadPath, uniqueFileName);

            try
            {
                await using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.File.CopyToAsync(stream);
                }
            }
            catch (Exception ex)
            {
                return (false, $"File upload failed: {ex.Message}");
            }

            // --- Step 3: Save metadata to DB ---
            var newPlan = new LessonPlan
            {
                TeacherId = teacherId,
                SubjectId = dto.SubjectId,
                Title = dto.Title,
                Description = dto.Description,
                OriginalFileName = dto.File.FileName,
                // We save the relative URL path for the client
                FilePath = $"/uploads/{uniqueFileName}",
                ContentType = dto.File.ContentType,
                CreatedAt = DateTime.UtcNow
            };

            await _lessonPlansCollection.InsertOneAsync(newPlan);
            return (true, newPlan);
        }

        public async Task<List<LessonPlan>> GetMyLessonPlansAsync(string teacherId)
        {
            return await _lessonPlansCollection.Find(lp => lp.TeacherId == teacherId)
                .SortByDescending(lp => lp.CreatedAt)
                .ToListAsync();
        }

        public async Task<LessonPlan?> GetLessonPlanByIdAsync(string id)
        {
            return await _lessonPlansCollection.Find(lp => lp.Id == id).FirstOrDefaultAsync();
        }

        public async Task<(bool IsSuccess, string Message)> DeleteLessonPlanAsync(string id, string teacherId)
        {
            // 1. Find the entry
            var plan = await _lessonPlansCollection.FindOneAndDeleteAsync(
                lp => lp.Id == id && lp.TeacherId == teacherId
            );

            if (plan == null)
            {
                return (false, "Lesson plan not found or you are not the owner.");
            }

            // 2. Delete the physical file
            try
            {
                // We must combine the WebRootPath with the stored relative path
                var physicalPath = Path.Combine(Path.GetDirectoryName(_uploadPath)!, plan.FilePath.TrimStart('/'));
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                }
            }
            catch (Exception ex)
            {
                // Log the error, but don't fail the operation
                Console.WriteLine($"Error deleting file: {ex.Message}");
            }

            return (true, "Delete successful.");
        }

        #endregion

        #region Exam Methods 

        public async Task<(bool IsSuccess, object Data)> CreateExamAsync(CreateExamDto dto, string teacherId)
        {
            // --- Step 1: Validate IDs ---
            if (await _schoolService.GetSubjectByIdAsync(dto.SubjectId) == null)
            {
                return (false, "SubjectId not found.");
            }

            // --- Step 2: Save the File ---
            if (dto.File == null || dto.File.Length == 0)
            {
                return (false, "File is missing.");
            }

            var extension = Path.GetExtension(dto.File.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(_uploadPath, uniqueFileName);

            try
            {
                await using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.File.CopyToAsync(stream);
                }
            }
            catch (Exception ex)
            {
                return (false, $"File upload failed: {ex.Message}");
            }

            // --- Step 3: Save metadata to DB ---
            var newExam = new Exam
            {
                TeacherId = teacherId,
                SubjectId = dto.SubjectId,
                Title = dto.Title,
                Description = dto.Description,
                OriginalFileName = dto.File.FileName,
                FilePath = $"/uploads/{uniqueFileName}",
                ContentType = dto.File.ContentType,
                CreatedAt = DateTime.UtcNow
            };

            await _examsCollection.InsertOneAsync(newExam);
            return (true, newExam);
        }

        public async Task<List<Exam>> GetMyExamsAsync(string teacherId)
        {
            return await _examsCollection.Find(e => e.TeacherId == teacherId)
                .SortByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        public async Task<Exam?> GetExamByIdAsync(string id)
        {
            return await _examsCollection.Find(e => e.Id == id).FirstOrDefaultAsync();
        }

        public async Task<(bool IsSuccess, string Message)> DeleteExamAsync(string id, string teacherId)
        {
            // 1. Find and delete entry
            var exam = await _examsCollection.FindOneAndDeleteAsync(
                e => e.Id == id && e.TeacherId == teacherId
            );

            if (exam == null)
            {
                return (false, "Exam not found or you are not the owner.");
            }

            // 2. Delete the physical file
            try
            {
                var physicalPath = Path.Combine(Path.GetDirectoryName(_uploadPath)!, exam.FilePath.TrimStart('/'));
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting file: {ex.Message}");
            }

            return (true, "Delete successful.");
        }

        #endregion
    }
}