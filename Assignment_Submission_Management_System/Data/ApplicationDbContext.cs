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
        public DbSet<StudentClass> StudentClasses { get; set; }   // <-- NEW
        public DbSet<EnrollmentRequest> EnrollmentRequests { get; set; }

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

            // 3. A student can be enrolled in the same class only once.
            modelBuilder.Entity<StudentClass>()
                .HasIndex(sc => new { sc.StudentId, sc.ClassId })
                .IsUnique();

            // ---- Indexes for Performance ----

            // Frequently queried columns
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Remove old ClassId index – no longer a column on User.
            // modelBuilder.Entity<User>().HasIndex(u => u.ClassId);   // REMOVE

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

            // ---- StudentClass relationships (many-to-many) ----
            modelBuilder.Entity<StudentClass>()
                .HasOne(sc => sc.Student)
                .WithMany(u => u.StudentClasses)
                .HasForeignKey(sc => sc.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentClass>()
                .HasOne(sc => sc.Class)
                .WithMany(c => c.StudentClasses)
                .HasForeignKey(sc => sc.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---- REMOVE the old User ↔ Class relationship ----
            // modelBuilder.Entity<User>()
            //     .HasOne(u => u.Class)
            //     .WithMany(c => c.Students)
            //     .HasForeignKey(u => u.ClassId)
            //     .OnDelete(DeleteBehavior.SetNull);

            // ---- TeacherAssignment relationships (unchanged) ----
            modelBuilder.Entity<TeacherAssignment>()
                .HasOne(ta => ta.Teacher)
                .WithMany(u => u.TeacherAssignments)
                .HasForeignKey(ta => ta.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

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

            // ---- Assignment relationships (unchanged) ----
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Teacher)
                .WithMany(u => u.CreatedAssignments)
                .HasForeignKey(a => a.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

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

            // ---- Submission relationships (unchanged) ----
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.Assignment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(s => s.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Submission>()
                .HasOne(s => s.Student)
                .WithMany(u => u.Submissions)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<EnrollmentRequest>()
                .HasIndex(er => new { er.StudentId, er.ClassId })
                .IsUnique(); // optional: prevent duplicate pending requests
        }
    }
}