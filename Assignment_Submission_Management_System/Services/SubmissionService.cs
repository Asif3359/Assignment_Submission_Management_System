using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.DTOs.Submission;
using Assignment_Submission_Management_System.Interfaces.Repositories;
using Assignment_Submission_Management_System.Interfaces.Services;
using Assignment_Submission_Management_System.Models;
using Assignment_Submission_Management_System.Models.Enums;

namespace Assignment_Submission_Management_System.Services
{
    public class SubmissionService : ISubmissionService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericRepository<Submission> _submissionRepo;
        private readonly IGenericRepository<Assignment> _assignmentRepo;
        private readonly IMapper _mapper;

        public SubmissionService(
            ApplicationDbContext context,
            IGenericRepository<Submission> submissionRepo,
            IGenericRepository<Assignment> assignmentRepo,
            IMapper mapper)
        {
            _context = context;
            _submissionRepo = submissionRepo;
            _assignmentRepo = assignmentRepo;
            _mapper = mapper;
        }

        public async Task<SubmissionResponseDto> SubmitAsync(SubmissionCreateDto createDto, long studentId)
        {
            // Check if assignment exists and is published
            var assignment = await _assignmentRepo.GetByIdAsync(createDto.AssignmentId);
            if (assignment == null)
                throw new KeyNotFoundException("Assignment not found.");

            if (!assignment.IsPublished)
                throw new InvalidOperationException("Assignment is not published yet.");

            if (DateTime.UtcNow > assignment.Deadline)
                throw new InvalidOperationException("Submission deadline has passed.");

            // Check if student already submitted
            var existing = await _submissionRepo
                .GetSingleOrDefaultAsync(s => s.AssignmentId == createDto.AssignmentId && s.StudentId == studentId);
            if (existing != null)
                throw new InvalidOperationException("You have already submitted this assignment. Use the update endpoint to modify.");

            var submission = new Submission
            {
                AssignmentId = createDto.AssignmentId,
                StudentId = studentId,
                Answer = createDto.Answer,
                SubmittedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = SubmissionStatus.Submitted
            };

            await _submissionRepo.AddAsync(submission);
            await _submissionRepo.SaveChangesAsync();

            // Reload with navigation properties
            var created = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstAsync(s => s.Id == submission.Id);

            return _mapper.Map<SubmissionResponseDto>(created);
        }

        public async Task<SubmissionResponseDto> UpdateSubmissionAsync(long id, SubmissionUpdateDto updateDto, long studentId)
        {
            var submission = await _submissionRepo.GetByIdAsync(id);
            if (submission == null)
                throw new KeyNotFoundException("Submission not found.");

            if (submission.StudentId != studentId)
                throw new UnauthorizedAccessException("You are not authorized to update this submission.");

            var assignment = await _assignmentRepo.GetByIdAsync(submission.AssignmentId);
            if (DateTime.UtcNow > assignment.Deadline)
                throw new InvalidOperationException("Cannot update submission after deadline.");

            submission.Answer = updateDto.Answer;
            submission.UpdatedAt = DateTime.UtcNow;
            submission.Status = SubmissionStatus.Resubmitted;

            _submissionRepo.Update(submission);
            await _submissionRepo.SaveChangesAsync();

            var updated = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstAsync(s => s.Id == submission.Id);

            return _mapper.Map<SubmissionResponseDto>(updated);
        }

        public async Task<SubmissionResponseDto> GradeSubmissionAsync(SubmissionGradeDto gradeDto, long teacherId)
        {
            var submission = await _submissionRepo.GetByIdAsync(gradeDto.SubmissionId);
            if (submission == null)
                throw new KeyNotFoundException("Submission not found.");

            // Verify teacher owns the assignment
            var assignment = await _context.Assignments
                .Include(a => a.Teacher)
                .FirstOrDefaultAsync(a => a.Id == submission.AssignmentId);
            if (assignment == null || assignment.TeacherId != teacherId)
                throw new UnauthorizedAccessException("You are not authorized to grade this submission.");

            submission.Marks = gradeDto.Marks;
            submission.Feedback = gradeDto.Feedback;
            submission.Status = SubmissionStatus.Graded;
            submission.UpdatedAt = DateTime.UtcNow;

            _submissionRepo.Update(submission);
            await _submissionRepo.SaveChangesAsync();

            var graded = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstAsync(s => s.Id == submission.Id);

            return _mapper.Map<SubmissionResponseDto>(graded);
        }

        public async Task<SubmissionResponseDto> GetSubmissionByIdAsync(long id)
        {
            var submission = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (submission == null)
                throw new KeyNotFoundException("Submission not found.");

            return _mapper.Map<SubmissionResponseDto>(submission);
        }

        public async Task<IEnumerable<SubmissionResponseDto>> GetSubmissionsByAssignmentAsync(long assignmentId, long teacherId)
        {
            var assignment = await _assignmentRepo.GetByIdAsync(assignmentId);
            if (assignment == null)
                throw new KeyNotFoundException("Assignment not found.");

            if (assignment.TeacherId != teacherId)
                throw new UnauthorizedAccessException("You are not authorized to view submissions for this assignment.");

            var submissions = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .Where(s => s.AssignmentId == assignmentId)
                .OrderByDescending(s => s.SubmittedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<SubmissionResponseDto>>(submissions);
        }

        public async Task<IEnumerable<SubmissionResponseDto>> GetSubmissionsByStudentAsync(long studentId)
        {
            var submissions = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .Where(s => s.StudentId == studentId)
                .OrderByDescending(s => s.SubmittedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<SubmissionResponseDto>>(submissions);
        }

        public async Task<bool> CanStudentSubmitAsync(long assignmentId, long studentId)
        {
            var assignment = await _assignmentRepo.GetByIdAsync(assignmentId);
            if (assignment == null) return false;
            if (!assignment.IsPublished) return false;
            if (DateTime.UtcNow > assignment.Deadline) return false;

            var existing = await _submissionRepo
                .GetSingleOrDefaultAsync(s => s.AssignmentId == assignmentId && s.StudentId == studentId);
            return existing == null;
        }
        
        public async Task<IEnumerable<SubmissionResponseDto>> GetAllSubmissionsAsync()
        {
            var submissions = await _context.Submissions
                .Include(s => s.Assignment)
                .Include(s => s.Student)
                .OrderByDescending(s => s.SubmittedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<SubmissionResponseDto>>(submissions);
        }
    }
}