using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Assignment_Submission_Management_System.DTOs.Auth;
using Assignment_Submission_Management_System.Tests.Helpers;

namespace Assignment_Submission_Management_System.Tests.IntegrationTests.Controllers;

public class AuthControllerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsCreated()
    {
        // Use a unique email to avoid conflict with seeded data
        var registerDto = new RegisterRequestDto
        {
            Name = "Test Student",
            Email = "student.integration@test.com",
            Password = "Test@123",
            Role = Models.Enums.Role.Student
            // ClassId is removed – students can register without a class
        };

        var response = await _client.PostAsJsonAsync("/api/Auth/register", registerDto);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var content = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        content.Should().NotBeNull();
        content.Email.Should().Be("student.integration@test.com");
        // Since no class was assigned, the lists should be empty
        content.ClassIds.Should().BeEmpty();
        content.ClassNames.Should().BeEmpty();
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        // Use the seeded teacher credentials (no registration needed)
        var loginDto = new LoginRequestDto { Email = "teacher@test.com", Password = "Teacher@123" };
        var response = await _client.PostAsJsonAsync("/api/Auth/login", loginDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        loginResponse.Should().NotBeNull();
        loginResponse.Token.Should().NotBeNullOrEmpty();
        loginResponse.Role.Should().Be("Teacher");
    }
}