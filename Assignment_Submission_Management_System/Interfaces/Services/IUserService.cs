using Assignment_Submission_Management_System.DTOs.User;

namespace Assignment_Submission_Management_System.Interfaces.Services
{
    public interface IUserService
    {
        Task<UserResponseDto> GetUserByIdAsync(long id);
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();
        Task<UserResponseDto> CreateUserAsync(UserCreateDto createDto);
        Task<UserResponseDto> UpdateUserAsync(long id, UserUpdateDto updateDto);
        Task<bool> DeleteUserAsync(long id);
    }
}