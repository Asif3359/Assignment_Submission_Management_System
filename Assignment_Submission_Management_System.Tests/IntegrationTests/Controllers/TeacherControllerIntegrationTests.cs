using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Assignment_Submission_Management_System.DTOs.Assignment;
using Assignment_Submission_Management_System.DTOs.Auth;
using Assignment_Submission_Management_System.Tests.Helpers;

namespace Assignment_Submission_Management_System.Tests.IntegrationTests.Controllers;

public class TeacherControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public TeacherControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> GetTeacherToken()
    {
        var loginDto = new LoginRequestDto { Email = "teacher@test.com", Password = "Teacher@123" };
        var loginResponse = await _client.PostAsJsonAsync("/api/Auth/login", loginDto);
        var content = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>();
        return content.Token;
    }

    [Fact]
    public async Task CreateAssignment_WithValidData_ReturnsCreated()
    {
        var token = await GetTeacherToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var dto = new AssignmentCreateDto
        {
            Title = "Integration Test Assignment",
            Description = "Created from test",
            Deadline = DateTime.UtcNow.AddDays(3),
            MaxMarks = 50,
            IsPublished = false,
            ClassId = 1,
            SubjectId = 1
        };

        var response = await _client.PostAsJsonAsync("/api/Teacher/assignments", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<AssignmentResponseDto>();
        created.Should().NotBeNull();
        created.Title.Should().Be("Integration Test Assignment");
    }

    [Fact]
    public async Task GetMyAssignments_ReturnsList()
    {
        var token = await GetTeacherToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/Teacher/assignments");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var assignments = await response.Content.ReadFromJsonAsync<List<AssignmentResponseDto>>();
        assignments.Should().NotBeNull();
        // Teacher 100 has at least the seeded assignments
        assignments.Should().HaveCountGreaterThanOrEqualTo(3);
    }

    [Fact]
    public async Task PublishAssignment_WhenOwner_ReturnsOk()
    {
        // First create an assignment (draft)
        var token = await GetTeacherToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var dto = new AssignmentCreateDto
        {
            Title = "Assignment to Publish",
            Deadline = DateTime.UtcNow.AddDays(2),
            MaxMarks = 100,
            IsPublished = false,
            ClassId = 1,
            SubjectId = 1
        };
        var createResponse = await _client.PostAsJsonAsync("/api/Teacher/assignments", dto);
        var created = await createResponse.Content.ReadFromJsonAsync<AssignmentResponseDto>();

        // Then publish it
        var publishResponse = await _client.PatchAsync($"/api/Teacher/assignments/{created.Id}/publish", null);
        publishResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify it's published
        var getResponse = await _client.GetAsync($"/api/Teacher/assignments/{created.Id}");
        var updated = await getResponse.Content.ReadFromJsonAsync<AssignmentResponseDto>();
        updated.IsPublished.Should().BeTrue();
    }

    [Fact]
    public async Task UnpublishAssignment_WhenOwner_ReturnsOk()
    {
        // First create an assignment (published)
        var token = await GetTeacherToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var dto = new AssignmentCreateDto
        {
            Title = "Assignment to Unpublish",
            Deadline = DateTime.UtcNow.AddDays(2),
            MaxMarks = 100,
            IsPublished = true,
            ClassId = 1,
            SubjectId = 1
        };
        var createResponse = await _client.PostAsJsonAsync("/api/Teacher/assignments", dto);
        var created = await createResponse.Content.ReadFromJsonAsync<AssignmentResponseDto>();

        // Then unpublish it
        var unpublishResponse = await _client.PatchAsync($"/api/Teacher/assignments/{created.Id}/unpublish", null);
        unpublishResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify it's unpublished
        var getResponse = await _client.GetAsync($"/api/Teacher/assignments/{created.Id}");
        var updated = await getResponse.Content.ReadFromJsonAsync<AssignmentResponseDto>();
        updated.IsPublished.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteAssignment_WhenOwner_ReturnsNoContent()
    {
        var token = await GetTeacherToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Create an assignment
        var dto = new AssignmentCreateDto
        {
            Title = "Assignment to Delete",
            Deadline = DateTime.UtcNow.AddDays(2),
            MaxMarks = 100,
            IsPublished = false,
            ClassId = 1,
            SubjectId = 1
        };
        var createResponse = await _client.PostAsJsonAsync("/api/Teacher/assignments", dto);
        var created = await createResponse.Content.ReadFromJsonAsync<AssignmentResponseDto>();

        // Delete it
        var deleteResponse = await _client.DeleteAsync($"/api/Teacher/assignments/{created.Id}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify it's gone
        var getResponse = await _client.GetAsync($"/api/Teacher/assignments/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateAssignment_WhenOwner_ReturnsOk()
    {
        var token = await GetTeacherToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Create an assignment
        var dto = new AssignmentCreateDto
        {
            Title = "Original Title",
            Deadline = DateTime.UtcNow.AddDays(2),
            MaxMarks = 100,
            IsPublished = false,
            ClassId = 1,
            SubjectId = 1
        };
        var createResponse = await _client.PostAsJsonAsync("/api/Teacher/assignments", dto);
        var created = await createResponse.Content.ReadFromJsonAsync<AssignmentResponseDto>();

        // Update it
        var updateDto = new AssignmentUpdateDto
        {
            Title = "Updated Title",
            MaxMarks = 90
        };
        var updateResponse = await _client.PutAsJsonAsync($"/api/Teacher/assignments/{created.Id}", updateDto);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await updateResponse.Content.ReadFromJsonAsync<AssignmentResponseDto>();
        updated.Title.Should().Be("Updated Title");
        updated.MaxMarks.Should().Be(90);
    }

    [Fact]
    public async Task CreateAssignment_WhenTeacherNotAssigned_ReturnsForbidden()
    {
        var token = await GetTeacherToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Teacher 100 is not assigned to class 3, subject 3
        var dto = new AssignmentCreateDto
        {
            Title = "Unauthorized Assignment",
            Deadline = DateTime.UtcNow.AddDays(2),
            MaxMarks = 100,
            IsPublished = false,
            ClassId = 3,
            SubjectId = 3
        };
        var response = await _client.PostAsJsonAsync("/api/Teacher/assignments", dto);
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
}