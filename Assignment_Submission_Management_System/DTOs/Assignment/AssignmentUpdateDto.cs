using System.ComponentModel.DataAnnotations;

namespace Assignment_Submission_Management_System.DTOs.Assignment
{
    public class AssignmentUpdateDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? Deadline { get; set; }
        [Range(0, double.MaxValue)]
        public decimal? MaxMarks { get; set; }
    }
}