using Assignment_Submission_Management_System.DTOs.Class;

namespace Assignment_Submission_Management_System.Interfaces.Services
{
    public interface IClassService
    {
        Task<ClassResponseDto> CreateClassAsync(ClassCreateDto createDto);
        Task<ClassResponseDto> UpdateClassAsync(long id, ClassUpdateDto updateDto);
        Task<bool> DeleteClassAsync(long id);
        Task<ClassResponseDto> GetClassByIdAsync(long id);
        Task<IEnumerable<ClassResponseDto>> GetAllClassesAsync();
    }
}