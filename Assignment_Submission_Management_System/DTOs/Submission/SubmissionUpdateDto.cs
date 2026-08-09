using System.ComponentModel.DataAnnotations;

namespace Assignment_Submission_Management_System.DTOs.Submission
{
    public class SubmissionUpdateDto
    {
        [Required]
        public string Answer { get; set; } = string.Empty;
    }
}