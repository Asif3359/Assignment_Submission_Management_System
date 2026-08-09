using System.Net;
using System.Net.Http.Json;
using Assignment_Submission_Management_System.DTOs.Assignment;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Assignment_Submission_Management_System.DTOs.Auth;
using Assignment_Submission_Management_System.DTOs.Class;
using Assignment_Submission_Management_System.DTOs.Enrollment;
using Assignment_Submission_Management_System.DTOs.Subject;
using Assignment_Submission_Management_System.DTOs.TeacherAssignment;
using Assignment_Submission_Management_System.Tests.Helpers;

namespace Assignment_Submission_Management_System.Tests.IntegrationTests.Controllers;

public class AdminControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AdminControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> GetAdminToken()
    {
        var loginDto = new LoginRequestDto { Email = "admin@test.com", Password = "Admin@123" };
        var loginResponse = await _client.PostAsJsonAsync("/api/Auth/login", loginDto);
        var content = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>();
        return content.Token;
    }

    private async Task<string> GetStudentToken()
    {
        var loginDto = new LoginRequestDto { Email = "student@test.com", Password = "Student@123" };
        var loginResponse = await _client.PostAsJsonAsync("/api/Auth/login", loginDto);
        var content = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>();
        return content.Token;
    }

    [Fact]
    public async Task CreateClass_WithValidData_ReturnsCreated()
    {
        var token = await GetAdminToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var dto = new ClassCreateDto { Name = "Grade 11A", Description = "Senior class" };
        var response = await _client.PostAsJsonAsync("/api/Admin/classes", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<ClassResponseDto>();
        created.Should().NotBeNull();
        created.Name.Should().Be("Grade 11A");
    }

    [Fact]
    public async Task CreateSubject_WithValidData_ReturnsCreated()
    {
        var token = await GetAdminToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var dto = new SubjectCreateDto { Name = "Biology", Description = "Life sciences" };
        var response = await _client.PostAsJsonAsync("/api/Admin/subjects", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<SubjectResponseDto>();
        created.Should().NotBeNull();
        created.Name.Should().Be("Biology");
    }

    [Fact]
    public async Task AssignTeacher_WithValidData_ReturnsOk()
    {
        var token = await GetAdminToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var classDto = new ClassCreateDto { Name = "Grade 10C" };
        var classResponse = await _client.PostAsJsonAsync("/api/Admin/classes", classDto);
        var newClass = await classResponse.Content.ReadFromJsonAsync<ClassResponseDto>();

        var subjectDto = new SubjectCreateDto { Name = "Chemistry" };
        var subjectResponse = await _client.PostAsJsonAsync("/api/Admin/subjects", subjectDto);
        var newSubject = await subjectResponse.Content.ReadFromJsonAsync<SubjectResponseDto>();

        var assignDto = new TeacherAssignmentCreateDto
        {
            TeacherId = 100,
            ClassId = newClass.Id,
            SubjectId = newSubject.Id
        };

        var response = await _client.PostAsJsonAsync("/api/Admin/assign-teacher", assignDto);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<TeacherAssignmentResponseDto>();
        result.Should().NotBeNull();
        result.TeacherId.Should().Be(100);
        result.ClassId.Should().Be(newClass.Id);
        result.SubjectId.Should().Be(newSubject.Id);
    }

    [Fact]
    public async Task GetTeacherAssignments_ReturnsList()
    {
        var token = await GetAdminToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/Admin/teacher-assignments");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var assignments = await response.Content.ReadFromJsonAsync<List<TeacherAssignmentResponseDto>>();
        assignments.Should().NotBeNull();
        assignments.Should().Contain(a => a.Id == 1);
        assignments.Should().Contain(a => a.Id == 2);
    }

    [Fact]
    public async Task GetEnrollmentRequests_ReturnsOk()
    {
        var token = await GetAdminToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/Admin/enrollment-requests");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task ApproveEnrollmentRequest_ReturnsOk()
    {
        // 1. Student requests enrollment to class 3
        var studentToken = await GetStudentToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", studentToken);
        var newRequest = await _client.PostAsJsonAsync("/api/Student/enroll", new EnrollmentRequestCreateDto { ClassId = 3 });
        var newRequestData = await newRequest.Content.ReadFromJsonAsync<EnrollmentRequestResponseDto>();

        // 2. Admin approves it
        var adminToken = await GetAdminToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);
        var response = await _client.PostAsync($"/api/Admin/enrollment-requests/{newRequestData.Id}/approve", null);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task RejectEnrollmentRequest_ReturnsOk()
    {
        // Create a request
        var studentToken = await GetStudentToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", studentToken);
        var newRequest = await _client.PostAsJsonAsync("/api/Student/enroll", new EnrollmentRequestCreateDto { ClassId = 3 });
        var newRequestData = await newRequest.Content.ReadFromJsonAsync<EnrollmentRequestResponseDto>();

        // Admin rejects it
        var adminToken = await GetAdminToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", adminToken);
        var response = await _client.DeleteAsync($"/api/Admin/enrollment-requests/{newRequestData.Id}");
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify it's gone
        var getResponse = await _client.GetAsync("/api/Admin/enrollment-requests");
        var requests = await getResponse.Content.ReadFromJsonAsync<List<EnrollmentRequestResponseDto>>();
        requests.Should().NotContain(r => r.Id == newRequestData.Id);
    }
}