using System.ComponentModel.DataAnnotations;
using Assignment_Submission_Management_System.Models.Enums;

namespace Assignment_Submission_Management_System.DTOs.User
{
    public class UserCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public Role Role { get; set; }

        public long? ClassId { get; set; } // Required for students
    }
}