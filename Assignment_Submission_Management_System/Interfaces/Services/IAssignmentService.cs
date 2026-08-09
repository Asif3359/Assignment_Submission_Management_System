using Assignment_Submission_Management_System.DTOs.Assignment;

namespace Assignment_Submission_Management_System.Interfaces.Services
{
    public interface IAssignmentService
    {
        Task<AssignmentResponseDto> CreateAssignmentAsync(AssignmentCreateDto createDto, long teacherId);
        Task<AssignmentResponseDto> UpdateAssignmentAsync(long id, AssignmentUpdateDto updateDto, long teacherId);
        Task<bool> DeleteAssignmentAsync(long id, long teacherId);
        Task<AssignmentResponseDto> GetAssignmentByIdAsync(long id);
        Task<IEnumerable<AssignmentResponseDto>> GetAssignmentsByClassAsync(long classId);
        Task<IEnumerable<AssignmentResponseDto>> GetAssignmentsByTeacherAsync(long teacherId);
        Task<IEnumerable<AssignmentResponseDto>> GetPublishedAssignmentsForStudentAsync(long studentId);
        Task<bool> PublishAssignmentAsync(long id, long teacherId);
        Task<bool> UnpublishAssignmentAsync(long id, long teacherId);
        Task<bool> IsDeadlinePassedAsync(long assignmentId);
        Task<IEnumerable<AssignmentResponseDto>> GetPublishedAssignmentsAsync();
    }
}