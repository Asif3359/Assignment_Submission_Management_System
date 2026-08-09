using Assignment_Submission_Management_System.Models.Enums;

namespace Assignment_Submission_Management_System.DTOs.Submission
{
    public class SubmissionResponseDto
    {
        public long Id { get; set; }
        public long AssignmentId { get; set; }
        public string AssignmentTitle { get; set; } = string.Empty;
        public long StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public decimal? Marks { get; set; }
        public string? Feedback { get; set; }
        public SubmissionStatus Status { get; set; }
    }
}