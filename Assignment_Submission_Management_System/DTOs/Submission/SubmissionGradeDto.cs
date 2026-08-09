using System.ComponentModel.DataAnnotations;

namespace Assignment_Submission_Management_System.DTOs.Submission
{
    public class SubmissionGradeDto
    {
        [Required]
        public long SubmissionId { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Marks { get; set; }

        [MaxLength(500)]
        public string? Feedback { get; set; }
    }
}