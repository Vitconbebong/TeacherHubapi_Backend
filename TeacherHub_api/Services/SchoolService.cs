#region Usings
using MongoDB.Driver;
using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;
#endregion

namespace TeacherHub.Api.Services
{
    /// <summary>
    /// Implements logic for managing school structure.
    /// </summary>
    public class SchoolService : ISchoolService
    {
        #region Fields

        private readonly IMongoCollection<Subject> _subjectsCollection;
        private readonly IMongoCollection<GradeBlock> _gradeBlocksCollection;
        private readonly IMongoCollection<ClassRoom> _classRoomsCollection;
        private readonly IMongoCollection<TeacherGroup> _teacherGroupsCollection;

        #endregion

        #region Constructor

        public SchoolService(IMongoDatabase database)
        {
            _subjectsCollection = database.GetCollection<Subject>("Subjects");
            _gradeBlocksCollection = database.GetCollection<GradeBlock>("GradeBlocks");
            _classRoomsCollection = database.GetCollection<ClassRoom>("ClassRooms");
            _teacherGroupsCollection = database.GetCollection<TeacherGroup>("TeacherGroups");
        }

        #endregion

        #region Subject Methods

        public async Task<List<Subject>> GetSubjectsAsync()
        {
            return await _subjectsCollection.Find(_ => true).ToListAsync();
        }

        public async Task<Subject?> GetSubjectByIdAsync(string id)
        {
            return await _subjectsCollection.Find(s => s.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Subject?> GetSubjectByCodeAsync(string code)
        {
            return await _subjectsCollection.Find(s => s.Code == code.ToUpper()).FirstOrDefaultAsync();
        }

        public async Task<Subject> CreateSubjectAsync(CreateSubjectDto dto)
        {
            var newSubject = new Subject
            {
                Name = dto.Name,
                Code = dto.Code.ToUpper(), // Always store code as uppercase
                Type = dto.Type,
                LessonsPerWeek = dto.LessonsPerWeek
            };

            await _subjectsCollection.InsertOneAsync(newSubject);
            return newSubject;
        }

        public async Task<bool> UpdateSubjectAsync(string id, UpdateSubjectDto dto)
        {
            var updateDefinition = Builders<Subject>.Update
                .Set(s => s.Name, dto.Name)
                .Set(s => s.Type, dto.Type)
                .Set(s => s.LessonsPerWeek, dto.LessonsPerWeek);

            var updateResult = await _subjectsCollection.UpdateOneAsync(
                s => s.Id == id,
                updateDefinition);

            return updateResult.IsAcknowledged && updateResult.ModifiedCount > 0;
        }

        public async Task<bool> DeleteSubjectAsync(string id)
        {
            var deleteResult = await _subjectsCollection.DeleteOneAsync(s => s.Id == id);
            return deleteResult.IsAcknowledged && deleteResult.DeletedCount > 0;
        }

        #endregion

        #region GradeBlock Methods

        public async Task<List<GradeBlock>> GetGradeBlocksAsync()
        {
            // Sort by level (Khối 1, Khối 2,...)
            return await _gradeBlocksCollection.Find(_ => true).SortBy(g => g.Level).ToListAsync();
        }

        public async Task<GradeBlock?> GetGradeBlockByIdAsync(string id)
        {
            return await _gradeBlocksCollection.Find(g => g.Id == id).FirstOrDefaultAsync();
        }

        public async Task<GradeBlock?> GetGradeBlockByLevelAsync(int level)
        {
            return await _gradeBlocksCollection.Find(g => g.Level == level).FirstOrDefaultAsync();
        }

        public async Task<GradeBlock> CreateGradeBlockAsync(CreateGradeBlockDto dto)
        {
            var newGradeBlock = new GradeBlock
            {
                Name = dto.Name,
                Level = dto.Level
            };

            await _gradeBlocksCollection.InsertOneAsync(newGradeBlock);
            return newGradeBlock;
        }

        public async Task<bool> UpdateGradeBlockAsync(string id, UpdateGradeBlockDto dto)
        {
            var updateDefinition = Builders<GradeBlock>.Update
                .Set(g => g.Name, dto.Name);

            var updateResult = await _gradeBlocksCollection.UpdateOneAsync(
                g => g.Id == id,
                updateDefinition);

            return updateResult.IsAcknowledged && updateResult.ModifiedCount > 0;
        }

        public async Task<bool> DeleteGradeBlockAsync(string id)
        {
            var deleteResult = await _gradeBlocksCollection.DeleteOneAsync(g => g.Id == id);
            return deleteResult.IsAcknowledged && deleteResult.DeletedCount > 0;
        }

        #endregion

        #region ClassRoom Methods

        public async Task<List<ClassRoom>> GetClassRoomsAsync()
        {
            return await _classRoomsCollection.Find(_ => true).ToListAsync();
        }

        public async Task<ClassRoom?> GetClassRoomByIdAsync(string id)
        {
            return await _classRoomsCollection.Find(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<ClassRoom?> GetClassRoomByNameAsync(string name)
        {
            // Case-insensitive search for class name
            return await _classRoomsCollection.Find(c => c.Name.ToLower() == name.ToLower()).FirstOrDefaultAsync();
        }

        public async Task<List<ClassRoom>> GetClassRoomsByGradeBlockIdAsync(string gradeBlockId)
        {
            return await _classRoomsCollection.Find(c => c.GradeBlockId == gradeBlockId).ToListAsync();
        }

        public async Task<ClassRoom> CreateClassRoomAsync(CreateClassRoomDto dto)
        {
            var newClassRoom = new ClassRoom
            {
                Name = dto.Name,

                // --- SỬA Ở ĐÂY ---
                // Kiểm tra nếu chuỗi rỗng thì gán là null
                GradeBlockId = string.IsNullOrEmpty(dto.GradeBlockId) ? null : dto.GradeBlockId

                // HomeroomTeacherId mặc định là null
            };

            await _classRoomsCollection.InsertOneAsync(newClassRoom);
            return newClassRoom;
        }

        public async Task<bool> UpdateClassRoomAsync(string id, UpdateClassRoomDto dto)
        {
            var updateDefinition = Builders<ClassRoom>.Update
                .Set(c => c.Name, dto.Name);

            var updateResult = await _classRoomsCollection.UpdateOneAsync(
                c => c.Id == id,
                updateDefinition);

            return updateResult.IsAcknowledged && updateResult.ModifiedCount > 0;
        }

        public async Task<bool> DeleteClassRoomAsync(string id)
        {
            var deleteResult = await _classRoomsCollection.DeleteOneAsync(c => c.Id == id);
            return deleteResult.IsAcknowledged && deleteResult.DeletedCount > 0;
        }

        public async Task<bool> AssignHomeroomTeacherAsync(string classRoomId, string teacherId)
        {
            // Gán GVCN (hoặc gỡ bỏ nếu teacherId là chuỗi rỗng)
            var updateDefinition = Builders<ClassRoom>.Update
                .Set(c => c.HomeroomTeacherId, teacherId);

            var updateResult = await _classRoomsCollection.UpdateOneAsync(
                c => c.Id == classRoomId,
                updateDefinition);

            return updateResult.IsAcknowledged && updateResult.ModifiedCount > 0;
        }

        #endregion

        #region TeacherGroup Methods

        public async Task<List<TeacherGroup>> GetTeacherGroupsAsync()
        {
            return await _teacherGroupsCollection.Find(_ => true).ToListAsync();
        }

        public async Task<TeacherGroup?> GetTeacherGroupByIdAsync(string id)
        {
            return await _teacherGroupsCollection.Find(g => g.Id == id).FirstOrDefaultAsync();
        }

        public async Task<TeacherGroup?> GetTeacherGroupByNameAsync(string name)
        {
            return await _teacherGroupsCollection.Find(g => g.Name.ToLower() == name.ToLower()).FirstOrDefaultAsync();
        }

        public async Task<TeacherGroup> CreateTeacherGroupAsync(CreateTeacherGroupDto dto)
        {
            var newGroup = new TeacherGroup
            {
                Name = dto.Name,
                Description = dto.Description
            };

            await _teacherGroupsCollection.InsertOneAsync(newGroup);
            return newGroup;
        }

        public async Task<bool> UpdateTeacherGroupAsync(string id, UpdateTeacherGroupDto dto)
        {
            var updateDefinition = Builders<TeacherGroup>.Update
                .Set(g => g.Name, dto.Name)
                .Set(g => g.Description, dto.Description);

            var updateResult = await _teacherGroupsCollection.UpdateOneAsync(
                g => g.Id == id,
                updateDefinition);

            return updateResult.IsAcknowledged && updateResult.ModifiedCount > 0;
        }

        public async Task<bool> DeleteTeacherGroupAsync(string id)
        {
            // TODO: Check if any Teacher is in this group before deleting.
            var deleteResult = await _teacherGroupsCollection.DeleteOneAsync(g => g.Id == id);
            return deleteResult.IsAcknowledged && deleteResult.DeletedCount > 0;
        }

        #endregion
    }
}