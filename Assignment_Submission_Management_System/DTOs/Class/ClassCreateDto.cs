using System.ComponentModel.DataAnnotations;

namespace Assignment_Submission_Management_System.DTOs.Class
{
    public class ClassCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}