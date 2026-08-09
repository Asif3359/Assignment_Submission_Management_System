using Moq;
using Xunit;
using FluentAssertions;
using Assignment_Submission_Management_System.Services;
using Assignment_Submission_Management_System.Interfaces.Repositories;
using Assignment_Submission_Management_System.Models;
using Assignment_Submission_Management_System.Models.Enums;
using Assignment_Submission_Management_System.DTOs.Auth;
using Assignment_Submission_Management_System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Assignment_Submission_Management_System.Tests.UnitTests.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_WithInvalidEmail_ThrowsUnauthorized()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "AuthTestDb")
            .Options;

        using var context = new ApplicationDbContext(options);
        var configMock = new Mock<IConfiguration>();
        var jwtSettings = new Dictionary<string, string>
        {
            {"JWT:Secret", "test-secret-key-32-characters-long"},
            {"JWT:ExpiryInMinutes", "60"},
            {"JWT:Issuer", "test"},
            {"JWT:Audience", "test"}
        };

        configMock.Setup(c => c["JWT:Secret"]).Returns("test-secret-key-32-characters-long");
        configMock.Setup(c => c["JWT:ExpiryInMinutes"]).Returns("60");
        configMock.Setup(c => c["JWT:Issuer"]).Returns("test");
        configMock.Setup(c => c["JWT:Audience"]).Returns("test");

        var service = new AuthService(context, configMock.Object);

        // Act
        Func<Task> act = async () => await service.LoginAsync(new LoginRequestDto
        {
            Email = "nonexistent@test.com",
            Password = "password"
        });

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid email or password.");
    }
}