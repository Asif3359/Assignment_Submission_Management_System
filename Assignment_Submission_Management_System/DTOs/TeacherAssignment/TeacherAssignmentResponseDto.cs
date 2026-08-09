namespace Assignment_Submission_Management_System.DTOs.TeacherAssignment
{
    public class TeacherAssignmentResponseDto
    {
        public long Id { get; set; }
        public long TeacherId { get; set; }
        public string TeacherName { get; set; } = string.Empty;
        public long ClassId { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public long SubjectId { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public DateTime AssignedDate { get; set; }
    }
}