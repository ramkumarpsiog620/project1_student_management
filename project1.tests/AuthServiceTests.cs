using Xunit;
using Moq;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using project1.DTOs;
using project1.Helpers;
using project1.Interfaces;
using project1.Models;
using project1.Services;

namespace project1.tests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> users = new();
    private readonly Mock<IDepartmentRepository> departments = new();
    private readonly PasswordHasher<User> hasher = new();
    private readonly AuthService service;

    public AuthServiceTests()
    {
        // Test-only configuration; never uses the application's real secrets.
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?> {
                ["Jwt:Key"] = new string('T', 64),
                ["Jwt:Issuer"] = "test-issuer",
                ["Jwt:Audience"] = "test-client",
                ["Registration:TeacherKey"] = "test-teacher-key"
            }).Build();
        departments.Setup(d => d.Exists(1)).Returns(true);
        service = new AuthService(users.Object, departments.Object, hasher,
            new JwtTokenGenerator(config), config);
    }

    private static RegisterRequest Request() => new()
    {
        Name = "Test Student", DateOfBirth = new DateTime(2003, 5, 1),
        Email = "student@example.com", Password = "Student123!",
        Designation = "Student", DepartmentId = 1
    };

    private User ExistingUser()
    {
        var user = new User(7, "Test Student", new DateTime(2003, 5, 1),
            "student@example.com", "", "Student", 1);
        return user with { PasswordHash = hasher.HashPassword(user, "Student123!") };
    }

    [Fact]
    public void Register_ValidStudent_CreatesUserWithHashedPassword()
    {
        var request = Request();
        User? saved = null;
        users.Setup(r => r.Create(It.IsAny<User>())).Callback<User>(u => saved = u).Returns(7);
        Assert.Equal(7, service.Register(request));
        Assert.NotNull(saved);
        Assert.NotEqual(request.Password, saved!.PasswordHash);
        Assert.NotEqual(PasswordVerificationResult.Failed,
            hasher.VerifyHashedPassword(saved, saved.PasswordHash, request.Password));
        users.Verify(r => r.Create(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public void Register_DuplicateEmail_Throws409()
    {
        users.Setup(r => r.FindByEmail("student@example.com")).Returns(ExistingUser());
        Assert.Equal(409, Assert.Throws<ApiException>(() => service.Register(Request())).Status);
        users.Verify(r => r.Create(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void Register_InvalidDepartment_Throws400()
    {
        var request = Request(); request.DepartmentId = 99;
        Assert.Equal(400, Assert.Throws<ApiException>(() => service.Register(request)).Status);
        users.Verify(r => r.Create(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void Register_TeacherWithWrongKey_Throws403()
    {
        var request = Request(); request.Designation = "Teacher"; request.TeacherKey = "wrong";
        Assert.Equal(403, Assert.Throws<ApiException>(() => service.Register(request)).Status);
        users.Verify(r => r.Create(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public void Login_ValidCredentials_ReturnsTokenAndUser()
    {
        users.Setup(r => r.FindByEmail("student@example.com")).Returns(ExistingUser());
        var result = service.Login(new LoginRequest { Email = "student@example.com", Password = "Student123!" });
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal(7, result.UserId);
        Assert.Equal("Student", result.Designation);
        Assert.Equal(1, result.DepartmentId);
    }

    [Fact]
    public void Login_WrongPassword_Throws401()
    {
        users.Setup(r => r.FindByEmail("student@example.com")).Returns(ExistingUser());
        Assert.Equal(401, Assert.Throws<ApiException>(() => service.Login(new LoginRequest
            { Email = "student@example.com", Password = "wrong-password" })).Status);
    }
}
