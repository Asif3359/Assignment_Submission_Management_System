using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.DTOs.Class;
using Assignment_Submission_Management_System.Interfaces.Repositories;
using Assignment_Submission_Management_System.Interfaces.Services;
using Assignment_Submission_Management_System.Models;

namespace Assignment_Submission_Management_System.Services
{
    public class ClassService : IClassService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericRepository<Class> _classRepo;
        private readonly IMapper _mapper;

        public ClassService(
            ApplicationDbContext context,
            IGenericRepository<Class> classRepo,
            IMapper mapper)
        {
            _context = context;
            _classRepo = classRepo;
            _mapper = mapper;
        }

        public async Task<ClassResponseDto> CreateClassAsync(ClassCreateDto createDto)
        {
            var entity = new Class
            {
                Name = createDto.Name,
                Description = createDto.Description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _classRepo.AddAsync(entity);
            await _classRepo.SaveChangesAsync();

            return _mapper.Map<ClassResponseDto>(entity);
        }

        public async Task<ClassResponseDto> UpdateClassAsync(long id, ClassUpdateDto updateDto)
        {
            var entity = await _classRepo.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Class with ID {id} not found");

            entity.Name = updateDto.Name ?? entity.Name;
            entity.Description = updateDto.Description ?? entity.Description;
            entity.UpdatedAt = DateTime.UtcNow;

            _classRepo.Update(entity);
            await _classRepo.SaveChangesAsync();

            return _mapper.Map<ClassResponseDto>(entity);
        }

        public async Task<bool> DeleteClassAsync(long id)
        {
            var entity = await _classRepo.GetByIdAsync(id);
            if (entity == null) return false;

            _classRepo.Delete(entity);
            await _classRepo.SaveChangesAsync();
            return true;
        }

        public async Task<ClassResponseDto> GetClassByIdAsync(long id)
        {
            var entity = await _context.Classes
                .Include(c => c.StudentClasses)   // changed from Students
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
                throw new KeyNotFoundException($"Class with ID {id} not found");

            return _mapper.Map<ClassResponseDto>(entity);
        }

        public async Task<IEnumerable<ClassResponseDto>> GetAllClassesAsync()
        {
            var entities = await _context.Classes
                .Include(c => c.StudentClasses)   // changed from Students
                .ToListAsync();

            return _mapper.Map<IEnumerable<ClassResponseDto>>(entities);
        }
    }
}