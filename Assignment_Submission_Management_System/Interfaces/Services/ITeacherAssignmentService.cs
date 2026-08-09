using Assignment_Submission_Management_System.DTOs.TeacherAssignment;

namespace Assignment_Submission_Management_System.Interfaces.Services
{
    public interface ITeacherAssignmentService
    {
        Task<TeacherAssignmentResponseDto> AssignTeacherAsync(TeacherAssignmentCreateDto createDto);
        Task<bool> RemoveAssignmentAsync(long id);
        Task<IEnumerable<TeacherAssignmentResponseDto>> GetAllAssignmentsAsync();
        Task<IEnumerable<TeacherAssignmentResponseDto>> GetAssignmentsByTeacherAsync(long teacherId);
        Task<IEnumerable<TeacherAssignmentResponseDto>> GetAssignmentsByClassAsync(long classId);
        Task<bool> IsTeacherAssignedAsync(long teacherId, long classId, long subjectId);
    }
}