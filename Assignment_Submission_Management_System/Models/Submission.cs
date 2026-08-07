using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Assignment_Submission_Management_System.Models.Enums;

namespace Assignment_Submission_Management_System.Models
{
    public class Submission
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long AssignmentId { get; set; }

        [Required]
        public long StudentId { get; set; }

        public string? Answer { get; set; }   // text; can be extended to file path

        [Required]
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public decimal? Marks { get; set; }   // null until graded

        [MaxLength(500)]
        public string? Feedback { get; set; }

        [Required]
        public SubmissionStatus Status { get; set; } = SubmissionStatus.Submitted;

        // Navigation properties
        [ForeignKey(nameof(AssignmentId))]
        public Assignment Assignment { get; set; } = null!;

        [ForeignKey(nameof(StudentId))]
        public User Student { get; set; } = null!;
    }
}