namespace Assignment_Submission_Management_System.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        
        // New: list of class IDs the student is enrolled in
        public List<long> ClassIds { get; set; } = new();

        // New: list of class names
        public List<string> ClassNames { get; set; } = new();

        public DateTime ExpiresAt { get; set; }
    }
}