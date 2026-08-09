using System.ComponentModel.DataAnnotations;

namespace Assignment_Submission_Management_System.DTOs.Enrollment
{
    public class EnrollmentRequestCreateDto
    {
        [Required]
        public long ClassId { get; set; }
    }
}