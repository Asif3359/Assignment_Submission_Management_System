using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment_Submission_Management_System.Models
{
    public class StudentClass
    {
        [Key]
        public long Id { get; set; }

        [Required]
        public long StudentId { get; set; }

        [Required]
        public long ClassId { get; set; }

        [Required]
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey(nameof(StudentId))]
        public User Student { get; set; } = null!;

        [ForeignKey(nameof(ClassId))]
        public Class Class { get; set; } = null!;
    }
}