using Assignment_Submission_Management_System.DTOs.Submission;

namespace Assignment_Submission_Management_System.Interfaces.Services
{
    public interface ISubmissionService
    {
        Task<SubmissionResponseDto> SubmitAsync(SubmissionCreateDto createDto, long studentId);
        Task<SubmissionResponseDto> UpdateSubmissionAsync(long id, SubmissionUpdateDto updateDto, long studentId);
        Task<SubmissionResponseDto> GradeSubmissionAsync(SubmissionGradeDto gradeDto, long teacherId);
        Task<SubmissionResponseDto> GetSubmissionByIdAsync(long id);
        Task<IEnumerable<SubmissionResponseDto>> GetSubmissionsByAssignmentAsync(long assignmentId, long teacherId);
        Task<IEnumerable<SubmissionResponseDto>> GetSubmissionsByStudentAsync(long studentId);
        Task<bool> CanStudentSubmitAsync(long assignmentId, long studentId);
        Task<IEnumerable<SubmissionResponseDto>> GetAllSubmissionsAsync();
    }
}