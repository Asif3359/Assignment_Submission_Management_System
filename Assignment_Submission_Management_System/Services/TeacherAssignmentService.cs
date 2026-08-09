using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.DTOs.TeacherAssignment;
using Assignment_Submission_Management_System.Interfaces.Repositories;
using Assignment_Submission_Management_System.Interfaces.Services;
using Assignment_Submission_Management_System.Models;
using Assignment_Submission_Management_System.Models.Enums;

namespace Assignment_Submission_Management_System.Services
{
    public class TeacherAssignmentService : ITeacherAssignmentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericRepository<TeacherAssignment> _assignmentRepo;
        private readonly IGenericRepository<User> _userRepo;
        private readonly IGenericRepository<Class> _classRepo;
        private readonly IGenericRepository<Subject> _subjectRepo;
        private readonly IMapper _mapper;

        public TeacherAssignmentService(
            ApplicationDbContext context,
            IGenericRepository<TeacherAssignment> assignmentRepo,
            IGenericRepository<User> userRepo,
            IGenericRepository<Class> classRepo,
            IGenericRepository<Subject> subjectRepo,
            IMapper mapper)
        {
            _context = context;
            _assignmentRepo = assignmentRepo;
            _userRepo = userRepo;
            _classRepo = classRepo;
            _subjectRepo = subjectRepo;
            _mapper = mapper;
        }

        public async Task<TeacherAssignmentResponseDto> AssignTeacherAsync(TeacherAssignmentCreateDto createDto)
        {
            // Validate teacher exists and is actually a teacher
            var teacher = await _userRepo.GetByIdAsync(createDto.TeacherId);
            if (teacher == null || teacher.Role != Role.Teacher)
                throw new KeyNotFoundException($"Teacher with ID {createDto.TeacherId} not found or is not a Teacher.");

            // Validate class and subject exist
            var classExists = await _classRepo.AnyAsync(c => c.Id == createDto.ClassId);
            if (!classExists)
                throw new KeyNotFoundException($"Class with ID {createDto.ClassId} not found.");

            var subjectExists = await _subjectRepo.AnyAsync(s => s.Id == createDto.SubjectId);
            if (!subjectExists)
                throw new KeyNotFoundException($"Subject with ID {createDto.SubjectId} not found.");

            // Check if already assigned (unique constraint will also prevent, but we check early for a friendly message)
            var existing = await _context.TeacherAssignments
                .FirstOrDefaultAsync(ta => ta.TeacherId == createDto.TeacherId
                                           && ta.ClassId == createDto.ClassId
                                           && ta.SubjectId == createDto.SubjectId);
            if (existing != null)
                throw new InvalidOperationException("Teacher is already assigned to this class and subject.");

            var assignment = new TeacherAssignment
            {
                TeacherId = createDto.TeacherId,
                ClassId = createDto.ClassId,
                SubjectId = createDto.SubjectId,
                AssignedDate = DateTime.UtcNow
            };

            await _assignmentRepo.AddAsync(assignment);
            await _assignmentRepo.SaveChangesAsync();

            // Reload with navigation properties
            var created = await _context.TeacherAssignments
                .Include(ta => ta.Teacher)
                .Include(ta => ta.Class)
                .Include(ta => ta.Subject)
                .FirstAsync(ta => ta.Id == assignment.Id);

            return _mapper.Map<TeacherAssignmentResponseDto>(created);
        }

        public async Task<bool> RemoveAssignmentAsync(long id)
        {
            var entity = await _assignmentRepo.GetByIdAsync(id);
            if (entity == null) return false;

            _assignmentRepo.Delete(entity);
            await _assignmentRepo.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TeacherAssignmentResponseDto>> GetAllAssignmentsAsync()
        {
            var entities = await _context.TeacherAssignments
                .Include(ta => ta.Teacher)
                .Include(ta => ta.Class)
                .Include(ta => ta.Subject)
                .OrderBy(ta => ta.Teacher.Name)
                .ThenBy(ta => ta.Class.Name)
                .ToListAsync();

            return _mapper.Map<IEnumerable<TeacherAssignmentResponseDto>>(entities);
        }

        public async Task<IEnumerable<TeacherAssignmentResponseDto>> GetAssignmentsByTeacherAsync(long teacherId)
        {
            var entities = await _context.TeacherAssignments
                .Include(ta => ta.Teacher)
                .Include(ta => ta.Class)
                .Include(ta => ta.Subject)
                .Where(ta => ta.TeacherId == teacherId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<TeacherAssignmentResponseDto>>(entities);
        }

        public async Task<IEnumerable<TeacherAssignmentResponseDto>> GetAssignmentsByClassAsync(long classId)
        {
            var entities = await _context.TeacherAssignments
                .Include(ta => ta.Teacher)
                .Include(ta => ta.Class)
                .Include(ta => ta.Subject)
                .Where(ta => ta.ClassId == classId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<TeacherAssignmentResponseDto>>(entities);
        }

        public async Task<bool> IsTeacherAssignedAsync(long teacherId, long classId, long subjectId)
        {
            return await _context.TeacherAssignments
                .AnyAsync(ta => ta.TeacherId == teacherId
                                && ta.ClassId == classId
                                && ta.SubjectId == subjectId);
        }
    }
}