using System.ComponentModel.DataAnnotations;

namespace Assignment_Submission_Management_System.DTOs.Assignment
{
    public class AssignmentCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal MaxMarks { get; set; }

        public bool IsPublished { get; set; } = false;

        [Required]
        public long ClassId { get; set; }

        [Required]
        public long SubjectId { get; set; }
    }
}