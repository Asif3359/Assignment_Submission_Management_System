using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.DTOs.Subject;
using Assignment_Submission_Management_System.Interfaces.Repositories;
using Assignment_Submission_Management_System.Interfaces.Services;
using Assignment_Submission_Management_System.Models;

namespace Assignment_Submission_Management_System.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly ApplicationDbContext _context;
        private readonly IGenericRepository<Subject> _subjectRepo;
        private readonly IMapper _mapper;

        public SubjectService(
            ApplicationDbContext context,
            IGenericRepository<Subject> subjectRepo,
            IMapper mapper)
        {
            _context = context;
            _subjectRepo = subjectRepo;
            _mapper = mapper;
        }

        public async Task<SubjectResponseDto> CreateSubjectAsync(SubjectCreateDto createDto)
        {
            var entity = new Subject
            {
                Name = createDto.Name,
                Description = createDto.Description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _subjectRepo.AddAsync(entity);
            await _subjectRepo.SaveChangesAsync();

            return _mapper.Map<SubjectResponseDto>(entity);
        }

        public async Task<SubjectResponseDto> UpdateSubjectAsync(long id, SubjectUpdateDto updateDto)
        {
            var entity = await _subjectRepo.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Subject with ID {id} not found");

            entity.Name = updateDto.Name ?? entity.Name;
            entity.Description = updateDto.Description ?? entity.Description;
            entity.UpdatedAt = DateTime.UtcNow;

            _subjectRepo.Update(entity);
            await _subjectRepo.SaveChangesAsync();

            return _mapper.Map<SubjectResponseDto>(entity);
        }

        public async Task<bool> DeleteSubjectAsync(long id)
        {
            var entity = await _subjectRepo.GetByIdAsync(id);
            if (entity == null) return false;

            _subjectRepo.Delete(entity);
            await _subjectRepo.SaveChangesAsync();
            return true;
        }

        public async Task<SubjectResponseDto> GetSubjectByIdAsync(long id)
        {
            var entity = await _context.Subjects
                .FirstOrDefaultAsync(s => s.Id == id);

            if (entity == null)
                throw new KeyNotFoundException($"Subject with ID {id} not found");

            return _mapper.Map<SubjectResponseDto>(entity);
        }

        public async Task<IEnumerable<SubjectResponseDto>> GetAllSubjectsAsync()
        {
            var entities = await _context.Subjects
                .OrderBy(s => s.Name)
                .ToListAsync();

            return _mapper.Map<IEnumerable<SubjectResponseDto>>(entities);
        }
    }
}