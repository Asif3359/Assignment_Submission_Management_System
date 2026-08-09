using System.ComponentModel.DataAnnotations;

namespace Assignment_Submission_Management_System.DTOs.Submission
{
    public class SubmissionCreateDto
    {
        [Required]
        public long AssignmentId { get; set; }

        [Required]
        public string Answer { get; set; } = string.Empty;
    }
}