using Microsoft.EntityFrameworkCore;
using Assignment_Submission_Management_System.Models;
using Assignment_Submission_Management_System.Models.Enums;

namespace Assignment_Submission_Management_System.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<TeacherAssignment> TeacherAssignments { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Submission> Submissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Unique Constraints ----

            // 1. A teacher can be assigned to a class-subject pair only once.
            modelBuilder.Entity<TeacherAssignment>()
                .HasIndex(ta => new { ta.TeacherId, ta.ClassId, ta.SubjectId })
                .IsUnique();

            // 2. A student can submit only once per assignment.
            modelBuilder.Entity<Submission>()
                .HasIndex(s => new { s.AssignmentId, s.StudentId })
                .IsUnique();

            // ---- Indexes for Performance ----

            // Frequently queried columns
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.ClassId);   // for filtering students by class

            modelBuilder.Entity<Assignment>()
                .HasIndex(a => new { a.ClassId, a.SubjectId });

            modelBuilder.Entity<Assignment>()
                .HasIndex(a => a.Deadline);

            modelBuilder.Entity<Assignment>()
                .HasIndex(a => a.TeacherId);

            modelBuilder.Entity<Submission>()
                .HasIndex(s => s.StudentId);

            modelBuilder.Entity<Submission>()
                .HasIndex(s => s.AssignmentId);

            // ---- Relationships ----

            // User (Student) -> Class (many-to-one)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Class)
                .WithMany(c => c.Students)
                .HasForeignKey(u => u.ClassId)
                .OnDelete(DeleteBehavior.SetNull);   // if a class is deleted, students' ClassId becomes null

            // TeacherAssignment relationships
            modelBuilder.Entity<TeacherAssignment>()
                .HasOne(ta => ta.Teacher)
                .WithMany(u => u.TeacherAssignments)
                .HasForeignKey(ta => ta.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);   // avoid accidental deletion of teachers with assignments

            modelBuilder.Entity<TeacherAssignment>()
                .HasOne(ta => ta.Class)
                .WithMany(c => c.TeacherAssignments)
                .HasForeignKey(ta => ta.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TeacherAssignment>()
                .HasOne(ta => ta.Subject)
                .WithMany(s => s.TeacherAssignments)
                .HasForeignKey(ta => ta.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // Assignment relationships
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Teacher)
                .WithMany(u => u.CreatedAssignments)
                .HasForeignKey(a => a.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);   // prevent orphan assignments if teacher is deleted

            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Class)
                .WithMany(c => c.Assignments)
                .HasForeignKey(a => a.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Subject)
                .WithMany(s => s.Assignments)
                .HasForeignKey(a => a.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // Submission relationships
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.Assignment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(s => s.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);   // don't cascade delete submissions if assignment is removed

            modelBuilder.Entity<Submission>()
                .HasOne(s => s.Student)
                .WithMany(u => u.Submissions)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);   // preserve submissions if student is deleted

            // ---- Seed Data (optional) ----
            // You can add seed data here or in a separate DbInitializer class.
        }
    }
}