using System.ComponentModel.DataAnnotations;

namespace Assignment_Submission_Management_System.DTOs.Enrollment
{
    public class EnrollmentRequestUpdateDto
    {
        [Required]
        public bool IsApproved { get; set; }
    }
}