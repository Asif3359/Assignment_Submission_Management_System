using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.DTOs.Enrollment;
using Assignment_Submission_Management_System.Interfaces.Repositories;
using Assignment_Submission_Management_System.Interfaces.Services;
using Assignment_Submission_Management_System.Models;
using Assignment_Submission_Management_System.Models.Enums;

namespace Assignment_Submission_Management_System.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericRepository<EnrollmentRequest> _enrollmentRepo;
        private readonly IGenericRepository<User> _userRepo;
        private readonly IGenericRepository<Class> _classRepo;
        private readonly IMapper _mapper;

        public EnrollmentService(
            ApplicationDbContext context,
            IGenericRepository<EnrollmentRequest> enrollmentRepo,
            IGenericRepository<User> userRepo,
            IGenericRepository<Class> classRepo,
            IMapper mapper)
        {
            _context = context;
            _enrollmentRepo = enrollmentRepo;
            _userRepo = userRepo;
            _classRepo = classRepo;
            _mapper = mapper;
        }

        public async Task<EnrollmentRequestResponseDto> CreateRequestAsync(long studentId, long classId)
        {
            // Check if student exists
            var student = await _userRepo.GetByIdAsync(studentId);
            if (student == null || student.Role != Role.Student)
                throw new KeyNotFoundException("Student not found.");

            // Check if class exists
            var classExists = await _classRepo.AnyAsync(c => c.Id == classId);
            if (!classExists)
                throw new KeyNotFoundException("Class not found.");

            // Check if student is already enrolled
            var alreadyEnrolled = await _context.StudentClasses
                .AnyAsync(sc => sc.StudentId == studentId && sc.ClassId == classId);
            if (alreadyEnrolled)
                throw new InvalidOperationException("Student is already enrolled in this class.");

            // Check if there's already a pending request
            var existing = await _context.EnrollmentRequests
                .FirstOrDefaultAsync(er => er.StudentId == studentId && er.ClassId == classId && !er.IsApproved);
            if (existing != null)
                throw new InvalidOperationException("A pending enrollment request already exists for this class.");

            var request = new EnrollmentRequest
            {
                StudentId = studentId,
                ClassId = classId,
                RequestedAt = DateTime.UtcNow,
                IsApproved = false
            };

            await _enrollmentRepo.AddAsync(request);
            await _enrollmentRepo.SaveChangesAsync();

            // Load navigation to map
            var created = await _context.EnrollmentRequests
                .Include(er => er.Student)
                .Include(er => er.Class)
                .FirstAsync(er => er.Id == request.Id);

            return _mapper.Map<EnrollmentRequestResponseDto>(created);
        }

        public async Task<IEnumerable<EnrollmentRequestResponseDto>> GetPendingRequestsAsync()
        {
            var requests = await _context.EnrollmentRequests
                .Include(er => er.Student)
                .Include(er => er.Class)
                .Where(er => !er.IsApproved)
                .OrderByDescending(er => er.RequestedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<EnrollmentRequestResponseDto>>(requests);
        }

        public async Task<EnrollmentRequestResponseDto> GetRequestByIdAsync(long id)
        {
            var request = await _context.EnrollmentRequests
                .Include(er => er.Student)
                .Include(er => er.Class)
                .FirstOrDefaultAsync(er => er.Id == id);

            if (request == null)
                throw new KeyNotFoundException("Enrollment request not found.");

            return _mapper.Map<EnrollmentRequestResponseDto>(request);
        }

        public async Task<EnrollmentRequestResponseDto> UpdateRequestAsync(long id, bool isApproved)
        {
            var request = await _enrollmentRepo.GetByIdAsync(id);
            if (request == null)
                throw new KeyNotFoundException("Enrollment request not found.");

            request.IsApproved = isApproved;
            if (isApproved)
            {
                request.ApprovedAt = DateTime.UtcNow;

                // Also add to StudentClasses
                var enrollment = new StudentClass
                {
                    StudentId = request.StudentId,
                    ClassId = request.ClassId,
                    EnrolledAt = DateTime.UtcNow
                };
                await _context.StudentClasses.AddAsync(enrollment);
            }

            _enrollmentRepo.Update(request);
            await _enrollmentRepo.SaveChangesAsync();

            var updated = await _context.EnrollmentRequests
                .Include(er => er.Student)
                .Include(er => er.Class)
                .FirstAsync(er => er.Id == request.Id);

            return _mapper.Map<EnrollmentRequestResponseDto>(updated);
        }
        
        public async Task<EnrollmentRequestResponseDto> ApproveRequestAsync(long id)
        {
            var request = await _context.EnrollmentRequests
                .Include(er => er.Student)
                .Include(er => er.Class)
                .FirstOrDefaultAsync(er => er.Id == id);

            if (request == null)
                throw new KeyNotFoundException("Enrollment request not found.");

            if (request.IsApproved)
                throw new InvalidOperationException("Request has already been approved.");

            // Mark as approved
            request.IsApproved = true;
            request.ApprovedAt = DateTime.UtcNow;

            // Add student to the class
            var enrollment = new StudentClass
            {
                StudentId = request.StudentId,
                ClassId = request.ClassId,
                EnrolledAt = DateTime.UtcNow
            };
            await _context.StudentClasses.AddAsync(enrollment);

            await _context.SaveChangesAsync();

            return _mapper.Map<EnrollmentRequestResponseDto>(request);
        }
        
        public async Task<IEnumerable<EnrollmentRequestResponseDto>> GetRequestsByStudentAsync(long studentId)
        {
            var requests = await _context.EnrollmentRequests
                .Include(er => er.Student)
                .Include(er => er.Class)
                .Where(er => er.StudentId == studentId)
                .OrderByDescending(er => er.RequestedAt)
                .ToListAsync();

            return _mapper.Map<IEnumerable<EnrollmentRequestResponseDto>>(requests);
        }

        public async Task<bool> DeleteRequestAsync(long id)
        {
            var request = await _enrollmentRepo.GetByIdAsync(id);
            if (request == null) return false;

            _enrollmentRepo.Delete(request);
            await _enrollmentRepo.SaveChangesAsync();
            return true;
        }
    }
}