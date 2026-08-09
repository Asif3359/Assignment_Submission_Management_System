using Assignment_Submission_Management_System.DTOs.Auth;

namespace Assignment_Submission_Management_System.Interfaces.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequestDto request);
        Task<LoginResponseDto> RegisterAsync(RegisterRequestDto request);
        Task<bool> ValidateTokenAsync(string token);
    }
}