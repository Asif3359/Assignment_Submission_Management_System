using System.ComponentModel.DataAnnotations;

namespace Assignment_Submission_Management_System.DTOs.TeacherAssignment
{
    public class TeacherAssignmentCreateDto
    {
        [Required]
        public long TeacherId { get; set; }

        [Required]
        public long ClassId { get; set; }

        [Required]
        public long SubjectId { get; set; }
    }
}