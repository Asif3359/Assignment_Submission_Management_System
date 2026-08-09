using Assignment_Submission_Management_System.Models.Enums;

namespace Assignment_Submission_Management_System.DTOs.User
{
    public class UserUpdateDto
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public Role? Role { get; set; }
        public long? ClassId { get; set; }
    }
}