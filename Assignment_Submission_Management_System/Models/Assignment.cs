using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assignment_Submission_Management_System.Models
{
    public class Assignment
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }  // can be long

        [Required]
        public DateTime Deadline { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Max marks must be a positive number.")]
        public decimal MaxMarks { get; set; }

        [Required]
        public bool IsPublished { get; set; } = false;

        [Required]
        public long TeacherId { get; set; }

        [Required]
        public long ClassId { get; set; }

        [Required]
        public long SubjectId { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey(nameof(TeacherId))]
        public User Teacher { get; set; } = null!;

        [ForeignKey(nameof(ClassId))]
        public Class Class { get; set; } = null!;

        [ForeignKey(nameof(SubjectId))]
        public Subject Subject { get; set; } = null!;

        public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
    }
}