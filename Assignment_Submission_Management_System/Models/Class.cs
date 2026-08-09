using System.ComponentModel.DataAnnotations;

namespace Assignment_Submission_Management_System.Models
{
    public class Class
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<TeacherAssignment> TeacherAssignments { get; set; } = new List<TeacherAssignment>();
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
        public ICollection<StudentClass> StudentClasses { get; set; } = new List<StudentClass>();
    }
}