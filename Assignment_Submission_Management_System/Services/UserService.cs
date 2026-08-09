using AutoMapper;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.DTOs.User;
using Assignment_Submission_Management_System.Interfaces.Repositories;
using Assignment_Submission_Management_System.Interfaces.Services;
using Assignment_Submission_Management_System.Models;
using Assignment_Submission_Management_System.Models.Enums;

namespace Assignment_Submission_Management_System.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericRepository<User> _userRepo;
        private readonly IGenericRepository<Class> _classRepo;
        private readonly IMapper _mapper;

        public UserService(
            ApplicationDbContext context,
            IGenericRepository<User> userRepo,
            IGenericRepository<Class> classRepo,
            IMapper mapper)
        {
            _context = context;
            _userRepo = userRepo;
            _classRepo = classRepo;
            _mapper = mapper;
        }

        public async Task<UserResponseDto> GetUserByIdAsync(long id)
        {
            var user = await _context.Users
                .Include(u => u.StudentClasses)
                    .ThenInclude(sc => sc.Class)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                throw new KeyNotFoundException($"User with ID {id} not found.");

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Include(u => u.StudentClasses)
                    .ThenInclude(sc => sc.Class)
                .OrderBy(u => u.Name)
                .ToListAsync();

            return _mapper.Map<IEnumerable<UserResponseDto>>(users);
        }

        public async Task<UserResponseDto> CreateUserAsync(UserCreateDto createDto)
        {
            // Check if email already exists
            if (await _userRepo.AnyAsync(u => u.Email == createDto.Email))
                throw new InvalidOperationException($"Email '{createDto.Email}' is already registered.");

            // Validate class if provided (for students)
            if (createDto.Role == Role.Student && createDto.ClassId.HasValue)
            {
                var classExists = await _classRepo.AnyAsync(c => c.Id == createDto.ClassId.Value);
                if (!classExists)
                    throw new KeyNotFoundException($"Class with ID {createDto.ClassId} not found.");
            }

            // Create user (ClassId no longer exists on User)
            var user = new User
            {
                Name = createDto.Name,
                Email = createDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(createDto.Password),
                Role = createDto.Role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();

            if (createDto.Role == Role.Student && createDto.ClassId.HasValue)
            {
                var studentClass = new StudentClass
                {
                    StudentId = user.Id,
                    ClassId = createDto.ClassId.Value,
                    EnrolledAt = DateTime.UtcNow
                };
                await _context.StudentClasses.AddAsync(studentClass);
                await _context.SaveChangesAsync();
            }

            var created = await _context.Users
                .Include(u => u.StudentClasses)
                    .ThenInclude(sc => sc.Class)
                .FirstAsync(u => u.Id == user.Id);

            return _mapper.Map<UserResponseDto>(created);
        }

        public async Task<UserResponseDto> UpdateUserAsync(long id, UserUpdateDto updateDto)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {id} not found.");

            // Update basic fields
            if (!string.IsNullOrEmpty(updateDto.Name))
                user.Name = updateDto.Name;

            if (!string.IsNullOrEmpty(updateDto.Email))
            {
                if (await _userRepo.AnyAsync(u => u.Email == updateDto.Email && u.Id != id))
                    throw new InvalidOperationException($"Email '{updateDto.Email}' is already registered.");
                user.Email = updateDto.Email;
            }

            if (!string.IsNullOrEmpty(updateDto.Password))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(updateDto.Password);

            if (updateDto.Role.HasValue)
                user.Role = updateDto.Role.Value;

            if (updateDto.ClassId.HasValue)
            {
                var classExists = await _classRepo.AnyAsync(c => c.Id == updateDto.ClassId.Value);
                if (!classExists)
                    throw new KeyNotFoundException($"Class with ID {updateDto.ClassId} not found.");
                
                var existingEnrollments = await _context.StudentClasses
                    .Where(sc => sc.StudentId == id)
                    .ToListAsync();
                _context.StudentClasses.RemoveRange(existingEnrollments);
                
                var newEnrollment = new StudentClass
                {
                    StudentId = id,
                    ClassId = updateDto.ClassId.Value,
                    EnrolledAt = DateTime.UtcNow
                };
                await _context.StudentClasses.AddAsync(newEnrollment);
                await _context.SaveChangesAsync();
            }

            user.UpdatedAt = DateTime.UtcNow;

            _userRepo.Update(user);
            await _userRepo.SaveChangesAsync();

            var updated = await _context.Users
                .Include(u => u.StudentClasses)
                    .ThenInclude(sc => sc.Class)
                .FirstAsync(u => u.Id == user.Id);

            return _mapper.Map<UserResponseDto>(updated);
        }

        public async Task<bool> DeleteUserAsync(long id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return false;
            var enrollments = await _context.StudentClasses
                .Where(sc => sc.StudentId == id)
                .ToListAsync();
            if (enrollments.Any())
                _context.StudentClasses.RemoveRange(enrollments);

            _userRepo.Delete(user);
            await _userRepo.SaveChangesAsync();
            return true;
        }
    }
}