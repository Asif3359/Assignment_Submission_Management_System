using AutoMapper;
using Moq;
using Xunit;
using FluentAssertions;
using Assignment_Submission_Management_System.Services;
using Assignment_Submission_Management_System.Interfaces.Repositories;
using Assignment_Submission_Management_System.Models;
using Assignment_Submission_Management_System.Models.Enums;
using Assignment_Submission_Management_System.DTOs.Assignment;
using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Assignment_Submission_Management_System.Tests.UnitTests.Services;

public class AssignmentServiceTests
{
    private readonly ApplicationDbContext _context;
    private readonly IGenericRepository<Assignment> _assignmentRepo;
    private readonly Mock<IGenericRepository<User>> _userRepoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly AssignmentService _service;

    public AssignmentServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new ApplicationDbContext(options);

        // Use real repository for Assignment
        _assignmentRepo = new GenericRepository<Assignment>(_context);
        _userRepoMock = new Mock<IGenericRepository<User>>();
        _mapperMock = new Mock<IMapper>();

        _service = new AssignmentService(
            _context,
            _assignmentRepo,
            _userRepoMock.Object,
            _mapperMock.Object);
    }

    [Fact]
    public async Task CreateAssignmentAsync_WhenTeacherNotFound_ThrowsKeyNotFoundException()
    {
        var teacherId = 1L;
        _userRepoMock.Setup(r => r.GetByIdAsync(teacherId))
            .ReturnsAsync((User)null);

        var dto = new AssignmentCreateDto { ClassId = 1, SubjectId = 1 };

        Func<Task> act = async () => await _service.CreateAssignmentAsync(dto, teacherId);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("Teacher not found.");
    }

    [Fact]
    public async Task CreateAssignmentAsync_WhenTeacherNotAssigned_ThrowsUnauthorizedAccessException()
    {
        var teacherId = 1L;
        var teacher = new User { Id = teacherId, Role = Role.Teacher };
        _userRepoMock.Setup(r => r.GetByIdAsync(teacherId))
            .ReturnsAsync(teacher);

        var dto = new AssignmentCreateDto
        {
            ClassId = 10,
            SubjectId = 20,
            Title = "Math HW",
            Deadline = DateTime.UtcNow.AddDays(1),
            MaxMarks = 100
        };

        Func<Task> act = async () => await _service.CreateAssignmentAsync(dto, teacherId);

        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("You are not assigned to this class and subject.");
    }
}