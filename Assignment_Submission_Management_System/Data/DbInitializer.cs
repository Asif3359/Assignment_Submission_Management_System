using Assignment_Submission_Management_System.Models;
using Assignment_Submission_Management_System.Models.Enums;
using BCrypt.Net;

namespace Assignment_Submission_Management_System.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // If any users exist, assume the database is already seeded
            if (context.Users.Any()) return;

            // ---- 1. Create demo users ----
            var admin = new User
            {
                Name = "Admin User",
                Email = "admin@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = Role.Admin,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var teacher = new User
            {
                Name = "Teacher User",
                Email = "teacher@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Teacher@123"),
                Role = Role.Teacher,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var student = new User
            {
                Name = "Student User",
                Email = "student@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123"),
                Role = Role.Student,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            context.Users.AddRange(admin, teacher, student);
            await context.SaveChangesAsync(); // Save to get IDs

            // ---- 2. Create 2 classes ----
            var class1 = new Class
            {
                Name = "Grade 10A",
                Description = "10th Grade A",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var class2 = new Class
            {
                Name = "Grade 10B",
                Description = "10th Grade B",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Classes.AddRange(class1, class2);
            await context.SaveChangesAsync();

            // ---- 3. Create 2 subjects ----
            var subject1 = new Subject
            {
                Name = "Mathematics",
                Description = "Algebra & Geometry",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var subject2 = new Subject
            {
                Name = "Physics",
                Description = "Mechanics & Optics",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Subjects.AddRange(subject1, subject2);
            await context.SaveChangesAsync();

            // ---- 4. Enroll student in class 1 ----
            var studentClass = new StudentClass
            {
                StudentId = student.Id,
                ClassId = class1.Id,
                EnrolledAt = DateTime.UtcNow
            };
            context.StudentClasses.Add(studentClass);
            await context.SaveChangesAsync();

            // ---- 5. Assign teacher to class 1 + subject 1, and class 2 + subject 2 ----
            var teacherAssignment1 = new TeacherAssignment
            {
                TeacherId = teacher.Id,
                ClassId = class1.Id,
                SubjectId = subject1.Id,
                AssignedDate = DateTime.UtcNow
            };
            var teacherAssignment2 = new TeacherAssignment
            {
                TeacherId = teacher.Id,
                ClassId = class2.Id,
                SubjectId = subject2.Id,
                AssignedDate = DateTime.UtcNow
            };
            context.TeacherAssignments.AddRange(teacherAssignment1, teacherAssignment2);
            await context.SaveChangesAsync();

            // ---- 6. Create 2 assignments (one published, one draft) ----
            var assignment1 = new Assignment
            {
                Title = "Math Assignment 1",
                Description = "Solve quadratic equations",
                Deadline = DateTime.UtcNow.AddDays(7),
                MaxMarks = 100,
                IsPublished = true,
                TeacherId = teacher.Id,
                ClassId = class1.Id,
                SubjectId = subject1.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var assignment2 = new Assignment
            {
                Title = "Physics Lab Report",
                Description = "Write a report on pendulum motion",
                Deadline = DateTime.UtcNow.AddDays(14),
                MaxMarks = 50,
                IsPublished = false,
                TeacherId = teacher.Id,
                ClassId = class2.Id,
                SubjectId = subject2.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Assignments.AddRange(assignment1, assignment2);
            await context.SaveChangesAsync();

            // ---- 7. Student submits to assignment 1 ----
            var submission = new Submission
            {
                AssignmentId = assignment1.Id,
                StudentId = student.Id,
                Answer = "x = 2, -3",
                SubmittedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                Status = SubmissionStatus.Submitted
            };
            context.Submissions.Add(submission);
            await context.SaveChangesAsync();

            // ---- 8. Student requests enrollment to class 2 (pending approval) ----
            var enrollmentRequest = new EnrollmentRequest
            {
                StudentId = student.Id,
                ClassId = class2.Id,
                RequestedAt = DateTime.UtcNow,
                IsApproved = false
            };
            context.EnrollmentRequests.Add(enrollmentRequest);
            await context.SaveChangesAsync();
        }
    }
}