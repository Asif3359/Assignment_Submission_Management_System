using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Assignment_Submission_Management_System.DTOs.Auth;
using Assignment_Submission_Management_System.DTOs.Assignment;
using Assignment_Submission_Management_System.DTOs.Enrollment;
using Assignment_Submission_Management_System.DTOs.Submission;
using Assignment_Submission_Management_System.Models.Enums;
using Assignment_Submission_Management_System.Tests.Helpers;

namespace Assignment_Submission_Management_System.Tests.IntegrationTests.Controllers;

public class StudentControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public StudentControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> GetStudentToken()
    {
        var loginDto = new LoginRequestDto { Email = "student@test.com", Password = "Student@123" };
        var loginResponse = await _client.PostAsJsonAsync("/api/Auth/login", loginDto);
        var content = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>();
        return content.Token;
    }

    private async Task<string> GetTeacherToken()
    {
        var loginDto = new LoginRequestDto { Email = "teacher@test.com", Password = "Teacher@123" };
        var loginResponse = await _client.PostAsJsonAsync("/api/Auth/login", loginDto);
        var content = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>();
        return content.Token;
    }

    private async Task<AssignmentResponseDto> CreateAssignmentForStudentClass()
    {
        var token = await GetTeacherToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var dto = new AssignmentCreateDto
        {
            Title = "Test Assignment for Student",
            Description = "Created in test",
            Deadline = DateTime.UtcNow.AddDays(5),
            MaxMarks = 100,
            IsPublished = true,
            ClassId = 1,
            SubjectId = 1
        };

        var response = await _client.PostAsJsonAsync("/api/Teacher/assignments", dto);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        return await response.Content.ReadFromJsonAsync<AssignmentResponseDto>();
    }

    [Fact]
    public async Task GetAssignments_ReturnsList()
    {
        var token = await GetStudentToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/Student/assignments");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var assignments = await response.Content.ReadFromJsonAsync<List<AssignmentResponseDto>>();
        assignments.Should().NotBeNull();
        // There should be at least the seeded published assignment for class 1
        assignments.Should().HaveCountGreaterThanOrEqualTo(1);
    }

    [Fact]
    public async Task SubmitAssignment_ValidData_ReturnsCreated()
    {
        // Create a new assignment first
        var assignment = await CreateAssignmentForStudentClass();

        var token = await GetStudentToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var dto = new SubmissionCreateDto
        {
            AssignmentId = assignment.Id,
            Answer = "This is my answer."
        };

        var response = await _client.PostAsJsonAsync("/api/Student/submissions", dto);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var submission = await response.Content.ReadFromJsonAsync<SubmissionResponseDto>();
        submission.Should().NotBeNull();
        submission.Answer.Should().Be("This is my answer.");
        submission.Status.Should().Be(SubmissionStatus.Submitted);
    }

    [Fact]
    public async Task UpdateSubmission_ValidData_ReturnsOk()
    {
        // Create assignment and submit
        var assignment = await CreateAssignmentForStudentClass();
        var token = await GetStudentToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var createDto = new SubmissionCreateDto { AssignmentId = assignment.Id, Answer = "initial" };
        var createResponse = await _client.PostAsJsonAsync("/api/Student/submissions", createDto);
        var created = await createResponse.Content.ReadFromJsonAsync<SubmissionResponseDto>();

        // Update
        var updateDto = new SubmissionUpdateDto { Answer = "updated answer" };
        var updateResponse = await _client.PutAsJsonAsync($"/api/Student/submissions/{created.Id}", updateDto);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await updateResponse.Content.ReadFromJsonAsync<SubmissionResponseDto>();
        updated.Answer.Should().Be("updated answer");
        updated.Status.Should().Be(SubmissionStatus.Resubmitted);
    }

    [Fact]
    public async Task GetMySubmissions_ReturnsList()
    {
        // Create assignment and submit
        var assignment = await CreateAssignmentForStudentClass();
        var token = await GetStudentToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var dto = new SubmissionCreateDto { AssignmentId = assignment.Id, Answer = "test" };
        await _client.PostAsJsonAsync("/api/Student/submissions", dto);

        var response = await _client.GetAsync("/api/Student/submissions");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var submissions = await response.Content.ReadFromJsonAsync<List<SubmissionResponseDto>>();
        submissions.Should().NotBeNull();
        // Should have at least the seeded one (from TestDataSeeder) + the one we just submitted
        submissions.Should().HaveCountGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task RequestEnrollment_WithValidClass_ReturnsOk()
    {
        var token = await GetStudentToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Use class 3, which is not enrolled and has no pending request
        var dto = new EnrollmentRequestCreateDto { ClassId = 3 };
        var response = await _client.PostAsJsonAsync("/api/Student/enroll", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<EnrollmentRequestResponseDto>();
        result.Should().NotBeNull();
        result.ClassId.Should().Be(3);
        result.IsApproved.Should().BeFalse();
    }

    [Fact]
    public async Task RequestEnrollment_ToAlreadyEnrolledClass_ReturnsBadRequest()
    {
        var token = await GetStudentToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Class 1 is already enrolled (seeded)
        var dto = new EnrollmentRequestCreateDto { ClassId = 1 };
        var response = await _client.PostAsJsonAsync("/api/Student/enroll", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var error = await response.Content.ReadAsStringAsync();
        error.Should().Contain("already enrolled");
    }
}