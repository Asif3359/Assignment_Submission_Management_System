namespace Assignment_Submission_Management_System.DTOs.Assignment
{
    public class AssignmentResponseDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime Deadline { get; set; }
        public decimal MaxMarks { get; set; }
        public bool IsPublished { get; set; }
        public long TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public long ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public long SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int SubmissionCount { get; set; }
        public bool IsDeadlinePassed { get; set; }
    }
}