using Assignment_Submission_Management_System.DTOs.Subject;

namespace Assignment_Submission_Management_System.Interfaces.Services
{
    public interface ISubjectService
    {
        Task<SubjectResponseDto> CreateSubjectAsync(SubjectCreateDto createDto);
        Task<SubjectResponseDto> UpdateSubjectAsync(long id, SubjectUpdateDto updateDto);
        Task<bool> DeleteSubjectAsync(long id);
        Task<SubjectResponseDto> GetSubjectByIdAsync(long id);
        Task<IEnumerable<SubjectResponseDto>> GetAllSubjectsAsync();
    }
}