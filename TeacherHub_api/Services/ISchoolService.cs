using TeacherHub.Api.Dtos;
using TeacherHub.Api.Models;

namespace TeacherHub.Api.Services
{
    /// <summary>
    /// Interface for managing school structure (Subjects, Grades, Classes).
    /// </summary>
    public interface ISchoolService
    {
        // --- Subject Methods ---
        Task<List<Subject>> GetSubjectsAsync();
        Task<Subject?> GetSubjectByIdAsync(string id);
        Task<Subject?> GetSubjectByCodeAsync(string code);
        Task<Subject> CreateSubjectAsync(CreateSubjectDto dto);
        Task<bool> UpdateSubjectAsync(string id, UpdateSubjectDto dto);
        Task<bool> DeleteSubjectAsync(string id);

        // --- GradeBlock Methods ---
        Task<List<GradeBlock>> GetGradeBlocksAsync();
        Task<GradeBlock?> GetGradeBlockByIdAsync(string id);
        Task<GradeBlock?> GetGradeBlockByLevelAsync(int level);
        Task<GradeBlock> CreateGradeBlockAsync(CreateGradeBlockDto dto);
        Task<bool> UpdateGradeBlockAsync(string id, UpdateGradeBlockDto dto);
        Task<bool> DeleteGradeBlockAsync(string id);

        // --- ClassRoom Methods ---
        Task<List<ClassRoom>> GetClassRoomsAsync();
        Task<ClassRoom?> GetClassRoomByIdAsync(string id);
        Task<ClassRoom?> GetClassRoomByNameAsync(string name);
        Task<List<ClassRoom>> GetClassRoomsByGradeBlockIdAsync(string gradeBlockId);
        Task<ClassRoom> CreateClassRoomAsync(CreateClassRoomDto dto);
        Task<bool> UpdateClassRoomAsync(string id, UpdateClassRoomDto dto);
        Task<bool> DeleteClassRoomAsync(string id);
        Task<bool> AssignHomeroomTeacherAsync(string classRoomId, string teacherId);

        // --- TeacherGroup Methods ---
        Task<List<TeacherGroup>> GetTeacherGroupsAsync();
        Task<TeacherGroup?> GetTeacherGroupByIdAsync(string id);
        Task<TeacherGroup?> GetTeacherGroupByNameAsync(string name);
        Task<TeacherGroup> CreateTeacherGroupAsync(CreateTeacherGroupDto dto);
        Task<bool> UpdateTeacherGroupAsync(string id, UpdateTeacherGroupDto dto);
        Task<bool> DeleteTeacherGroupAsync(string id);
    }
}