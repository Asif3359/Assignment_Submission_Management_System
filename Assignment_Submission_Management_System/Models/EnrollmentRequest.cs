using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment_Submission_Management_System.Models
{
    public class EnrollmentRequest
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long StudentId { get; set; }

        [Required]
        public long ClassId { get; set; }

        [Required]
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public bool IsApproved { get; set; } = false;

        public DateTime? ApprovedAt { get; set; }

        // Navigation properties
        [ForeignKey(nameof(StudentId))]
        public User Student { get; set; } = null!;

        [ForeignKey(nameof(ClassId))]
        public Class Class { get; set; } = null!;
    }
}