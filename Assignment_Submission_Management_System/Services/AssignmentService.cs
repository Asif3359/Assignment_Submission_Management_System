using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.DTOs.Assignment;
using Assignment_Submission_Management_System.Interfaces.Repositories;
using Assignment_Submission_Management_System.Interfaces.Services;
using Assignment_Submission_Management_System.Models;

namespace Assignment_Submission_Management_System.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericRepository<Assignment> _assignmentRepo;
        private readonly IGenericRepository<User> _userRepo;
        private readonly IMapper _mapper;

        public AssignmentService(
            ApplicationDbContext context,
            IGenericRepository<Assignment> assignmentRepo,
            IGenericRepository<User> userRepo,
            IMapper mapper)
        {
            _context = context;
            _assignmentRepo = assignmentRepo;
            _userRepo = userRepo;
            _mapper = mapper;
        }

        public async Task<AssignmentResponseDto> CreateAssignmentAsync(AssignmentCreateDto createDto, long teacherId)
        {
            // Check teacher exists
            var teacher = await _userRepo.GetByIdAsync(teacherId);
            if (teacher == null)
                throw new KeyNotFoundException("Teacher not found.");

            // Verify teacher is assigned to this class + subject
            var isAssigned = await _context.TeacherAssignments
                .AnyAsync(ta => ta.TeacherId == teacherId &&
                               ta.ClassId == createDto.ClassId &&
                               ta.SubjectId == createDto.SubjectId);
            if (!isAssigned)
                throw new UnauthorizedAccessException("You are not assigned to this class and subject.");

            var assignment = new Assignment
            {
                Title = createDto.Title,
                Description = createDto.Description,
                Deadline = createDto.Deadline.ToUniversalTime(),
                MaxMarks = createDto.MaxMarks,
                IsPublished = createDto.IsPublished,
                TeacherId = teacherId,
                ClassId = createDto.ClassId,
                SubjectId = createDto.SubjectId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _assignmentRepo.AddAsync(assignment);
            await _assignmentRepo.SaveChangesAsync();

            // Reload with navigation properties for mapping
            var created = await _context.Assignments
                .Include(a => a.Teacher)
                .Include(a => a.Class)
                .Include(a => a.Subject)
                .FirstAsync(a => a.Id == assignment.Id);

            return _mapper.Map<AssignmentResponseDto>(created);
        }

        public async Task<AssignmentResponseDto> UpdateAssignmentAsync(long id, AssignmentUpdateDto updateDto, long teacherId)
        {
            var assignment = await _assignmentRepo.GetByIdAsync(id);
            if (assignment == null)
                throw new KeyNotFoundException("Assignment not found.");

            if (assignment.TeacherId != teacherId)
                throw new UnauthorizedAccessException("You are not authorized to update this assignment.");

            assignment.Title = updateDto.Title ?? assignment.Title;
            assignment.Description = updateDto.Description ?? assignment.Description;
            assignment.Deadline = updateDto.Deadline?.ToUniversalTime() ?? assignment.Deadline;
            assignment.MaxMarks = updateDto.MaxMarks ?? assignment.MaxMarks;
            assignment.UpdatedAt = DateTime.UtcNow;

            _assignmentRepo.Update(assignment);
            await _assignmentRepo.SaveChangesAsync();

            var updated = await _context.Assignments
                .Include(a => a.Teacher)
                .Include(a => a.Class)
                .Include(a => a.Subject)
                .FirstAsync(a => a.Id == assignment.Id);

            return _mapper.Map<AssignmentResponseDto>(updated);
        }

        public async Task<bool> DeleteAssignmentAsync(long id, long teacherId)
        {
            var assignment = await _assignmentRepo.GetByIdAsync(id);
            if (assignment == null) return false;

            if (assignment.TeacherId != teacherId)
                throw new UnauthorizedAccessException("You are not authorized to delete this assignment.");

            _assignmentRepo.Delete(assignment);
            await _assignmentRepo.SaveChangesAsync();
            return true;
        }

        public async Task<AssignmentResponseDto> GetAssignmentByIdAsync(long id)
        {
            var assignment = await _context.Assignments
                .Include(a => a.Teacher)
                .Include(a => a.Class)
                .Include(a => a.Subject)
                .Include(a => a.Submissions)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (assignment == null)
                throw new KeyNotFoundException("Assignment not found.");

            return _mapper.Map<AssignmentResponseDto>(assignment);
        }

        public async Task<IEnumerable<AssignmentResponseDto>> GetAssignmentsByClassAsync(long classId)
        {
            var assignments = await _context.Assignments
                .Include(a => a.Teacher)
                .Include(a => a.Class)
                .Include(a => a.Subject)
                .Include(a => a.Submissions)
                .Where(a => a.ClassId == classId && a.IsPublished)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AssignmentResponseDto>>(assignments);
        }

        public async Task<IEnumerable<AssignmentResponseDto>> GetAssignmentsByTeacherAsync(long teacherId)
        {
            var assignments = await _context.Assignments
                .Include(a => a.Teacher)
                .Include(a => a.Class)
                .Include(a => a.Subject)
                .Include(a => a.Submissions)
                .Where(a => a.TeacherId == teacherId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AssignmentResponseDto>>(assignments);
        }

        public async Task<IEnumerable<AssignmentResponseDto>> GetPublishedAssignmentsForStudentAsync(long studentId)
        {
            // Get all class IDs the student is enrolled in via StudentClasses
            var classIds = await _context.StudentClasses
                .Where(sc => sc.StudentId == studentId)
                .Select(sc => sc.ClassId)
                .ToListAsync();

            if (!classIds.Any())
                return Enumerable.Empty<AssignmentResponseDto>();

            var assignments = await _context.Assignments
                .Include(a => a.Teacher)
                .Include(a => a.Class)
                .Include(a => a.Subject)
                .Include(a => a.Submissions)
                .Where(a => classIds.Contains(a.ClassId) && a.IsPublished)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AssignmentResponseDto>>(assignments);
        }

        public async Task<bool> PublishAssignmentAsync(long id, long teacherId)
        {
            var assignment = await _assignmentRepo.GetByIdAsync(id);
            if (assignment == null) return false;

            if (assignment.TeacherId != teacherId)
                throw new UnauthorizedAccessException("You are not authorized to publish this assignment.");

            assignment.IsPublished = true;
            assignment.UpdatedAt = DateTime.UtcNow;
            _assignmentRepo.Update(assignment);
            await _assignmentRepo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UnpublishAssignmentAsync(long id, long teacherId)
        {
            var assignment = await _assignmentRepo.GetByIdAsync(id);
            if (assignment == null) return false;

            if (assignment.TeacherId != teacherId)
                throw new UnauthorizedAccessException("You are not authorized to unpublish this assignment.");

            assignment.IsPublished = false;
            assignment.UpdatedAt = DateTime.UtcNow;
            _assignmentRepo.Update(assignment);
            await _assignmentRepo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsDeadlinePassedAsync(long assignmentId)
        {
            var assignment = await _assignmentRepo.GetByIdAsync(assignmentId);
            if (assignment == null)
                throw new KeyNotFoundException("Assignment not found.");

            return DateTime.UtcNow > assignment.Deadline;
        }

        public async Task<IEnumerable<AssignmentResponseDto>> GetPublishedAssignmentsAsync()
        {
            var assignments = await _context.Assignments
                .Include(a => a.Teacher)
                .Include(a => a.Class)
                .Include(a => a.Subject)
                .Include(a => a.Submissions)
                .Where(a => a.IsPublished)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AssignmentResponseDto>>(assignments);
        }
    }
}