using Assignment_Submission_Management_System.Models.Enums;

namespace Assignment_Submission_Management_System.DTOs.User
{
    public class UserResponseDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Role Role { get; set; }

        // New: list of class IDs the student is enrolled in
        public List<long> ClassIds { get; set; } = new();

        // New: list of class names
        public List<string> ClassNames { get; set; } = new();

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}