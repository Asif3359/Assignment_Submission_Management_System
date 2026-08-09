using AutoMapper;
using Moq;
using Xunit;
using FluentAssertions;
using Assignment_Submission_Management_System.Services;
using Assignment_Submission_Management_System.Interfaces.Repositories;
using Assignment_Submission_Management_System.Models;
using Assignment_Submission_Management_System.Models.Enums;
using Assignment_Submission_Management_System.DTOs.Submission;
using Assignment_Submission_Management_System.Data;
using Assignment_Submission_Management_System.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Assignment_Submission_Management_System.Tests.UnitTests.Services;

public class SubmissionServiceTests
{
    private readonly ApplicationDbContext _context;
    private readonly IGenericRepository<Submission> _submissionRepo;
    private readonly Mock<IGenericRepository<Assignment>> _assignmentRepoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly SubmissionService _service;

    public SubmissionServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new ApplicationDbContext(options);
        _submissionRepo = new GenericRepository<Submission>(_context);
        _assignmentRepoMock = new Mock<IGenericRepository<Assignment>>();
        _mapperMock = new Mock<IMapper>();
        _service = new SubmissionService(_context, _submissionRepo, _assignmentRepoMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task SubmitAsync_WhenAssignmentNotFound_ThrowsKeyNotFoundException()
    {
        _assignmentRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<long>()))
            .ReturnsAsync((Assignment)null);

        var dto = new SubmissionCreateDto { AssignmentId = 99, Answer = "test" };

        Func<Task> act = async () => await _service.SubmitAsync(dto, 1);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("Assignment not found.");
    }

    [Fact]
    public async Task SubmitAsync_WhenAssignmentNotPublished_ThrowsInvalidOperationException()
    {
        var assignment = new Assignment { Id = 1, IsPublished = false, Deadline = DateTime.UtcNow.AddDays(1) };
        _assignmentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(assignment);

        var dto = new SubmissionCreateDto { AssignmentId = 1, Answer = "test" };

        Func<Task> act = async () => await _service.SubmitAsync(dto, 1);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Assignment is not published yet.");
    }

    [Fact]
    public async Task SubmitAsync_WhenAfterDeadline_ThrowsInvalidOperationException()
    {
        var assignment = new Assignment { Id = 1, IsPublished = true, Deadline = DateTime.UtcNow.AddDays(-1) };
        _assignmentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(assignment);

        var dto = new SubmissionCreateDto { AssignmentId = 1, Answer = "test" };

        Func<Task> act = async () => await _service.SubmitAsync(dto, 1);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Submission deadline has passed.");
    }

    [Fact]
    public async Task SubmitAsync_WhenAlreadySubmitted_ThrowsInvalidOperationException()
    {
        var assignment = new Assignment { Id = 1, IsPublished = true, Deadline = DateTime.UtcNow.AddDays(1) };
        _assignmentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(assignment);

        // Add an existing submission for the same student and assignment
        var existing = new Submission { AssignmentId = 1, StudentId = 1 };
        _context.Submissions.Add(existing);
        await _context.SaveChangesAsync();

        var dto = new SubmissionCreateDto { AssignmentId = 1, Answer = "test" };

        Func<Task> act = async () => await _service.SubmitAsync(dto, 1);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("You have already submitted this assignment. Use the update endpoint to modify.");
    }
    
    // Add similar tests for UpdateSubmissionAsync, GradeSubmissionAsync, etc.
}