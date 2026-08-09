using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.Models;
using Assignment_Submission_Management_System.Models.Enums;
using BCrypt.Net;

namespace Assignment_Submission_Management_System.Tests.Helpers;

public static class TestDataSeeder
{
    public static void Seed(ApplicationDbContext context)
    {
        context.Database.EnsureCreated();

        // ---- 1. Seed Classes ----
        if (!context.Classes.Any())
        {
            var classes = new List<Class>
            {
                new() { Id = 1, Name = "Grade 10A", Description = "10th Grade A", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { Id = 2, Name = "Grade 10B", Description = "10th Grade B", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { Id = 3, Name = "Grade 10C", Description = "10th Grade C", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };
            context.Classes.AddRange(classes);
        }

        // ---- 2. Seed Subjects ----
        if (!context.Subjects.Any())
        {
            var subjects = new List<Subject>
            {
                new() { Id = 1, Name = "Mathematics", Description = "Algebra & Geometry", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { Id = 2, Name = "Physics", Description = "Mechanics & Optics", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { Id = 3, Name = "Chemistry", Description = "Organic Chemistry", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };
            context.Subjects.AddRange(subjects);
        }

        // ---- 3. Seed Users ----
        if (!context.Users.Any())
        {
            var teacher = new User
            {
                Id = 100,
                Name = "Test Teacher",
                Email = "teacher@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Teacher@123"),
                Role = Role.Teacher,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var student = new User
            {
                Id = 200,
                Name = "Test Student",
                Email = "student@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Student@123"),
                Role = Role.Student,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            var admin = new User
            {
                Id = 300,
                Name = "Test Admin",
                Email = "admin@test.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = Role.Admin,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Users.AddRange(teacher, student, admin);
        }

        // ---- 4. Seed StudentClass (enroll student in class 1) ----
        if (!context.StudentClasses.Any())
        {
            var studentClass = new StudentClass
            {
                StudentId = 200,
                ClassId = 1,
                EnrolledAt = DateTime.UtcNow
            };
            context.StudentClasses.Add(studentClass);
        }

        // ---- 5. Seed TeacherAssignments ----
        if (!context.TeacherAssignments.Any())
        {
            var teacherAssignments = new List<TeacherAssignment>
            {
                new() { TeacherId = 100, ClassId = 1, SubjectId = 1, AssignedDate = DateTime.UtcNow },
                new() { TeacherId = 100, ClassId = 2, SubjectId = 2, AssignedDate = DateTime.UtcNow }
            };
            context.TeacherAssignments.AddRange(teacherAssignments);
        }

        // ---- 6. Seed Assignments ----
        if (!context.Assignments.Any())
        {
            var assignments = new List<Assignment>
            {
                new() { Id = 10, Title = "Math Assignment 1", Description = "Solve quadratic equations", Deadline = DateTime.UtcNow.AddDays(7), MaxMarks = 100, IsPublished = true, TeacherId = 100, ClassId = 1, SubjectId = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { Id = 20, Title = "Physics Lab Report", Description = "Write a report on pendulum motion", Deadline = DateTime.UtcNow.AddDays(14), MaxMarks = 50, IsPublished = false, TeacherId = 100, ClassId = 2, SubjectId = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new() { Id = 30, Title = "Chemistry Assignment", Description = "Organic compounds", Deadline = DateTime.UtcNow.AddDays(10), MaxMarks = 80, IsPublished = true, TeacherId = 100, ClassId = 3, SubjectId = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };
            context.Assignments.AddRange(assignments);
        }

        // ---- 7. Seed Submissions ----
        if (!context.Submissions.Any())
        {
            var submissions = new List<Submission>
            {
                new() { AssignmentId = 10, StudentId = 200, Answer = "x = 2, -3", SubmittedAt = DateTime.UtcNow.AddDays(-1), UpdatedAt = DateTime.UtcNow.AddDays(-1), Status = SubmissionStatus.Submitted }
            };
            context.Submissions.AddRange(submissions);
        }

        // ---- 8. Ensure assignments for class 2 and 3 are published ----
        var class2Assignment = context.Assignments.FirstOrDefault(a => a.ClassId == 2);
        if (class2Assignment != null && !class2Assignment.IsPublished)
        {
            class2Assignment.IsPublished = true;
        }
        var class3Assignment = context.Assignments.FirstOrDefault(a => a.ClassId == 3);
        if (class3Assignment != null && !class3Assignment.IsPublished)
        {
            class3Assignment.IsPublished = true;
        }

        context.SaveChanges();
    }
}