using Moq;
using StayEasy.Identity.Application.DTOs;
using StayEasy.Identity.Application.Interfaces;
using StayEasy.Identity.Application.Models;
using StayEasy.Identity.Application.Services;

namespace StayEasy.Identity.UnitTests;

[TestFixture]
public class IdentityServiceTests
{
    private Mock<IUserRepository> _userRepositoryMock = null!;
    private Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock = null!;
    private Mock<IPasswordService> _passwordServiceMock = null!;
    private Mock<ITokenService> _tokenServiceMock = null!;
    private IdentityService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
        _passwordServiceMock = new Mock<IPasswordService>();
        _tokenServiceMock = new Mock<ITokenService>();

        _service = new IdentityService(
            _userRepositoryMock.Object,
            _refreshTokenRepositoryMock.Object,
            _passwordServiceMock.Object,
            _tokenServiceMock.Object);
    }

    [Test]
    public void LoginAsync_UnknownEmail_ThrowsUnauthorizedAccessException()
    {
        var request = new LoginRequestDto
        {
            Email = "unknown@example.com",
            Password = "Password123!"
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _service.LoginAsync(request));
    }

    [Test]
    public void LoginAsync_WrongPassword_ThrowsUnauthorizedAccessException()
    {
        var request = new LoginRequestDto
        {
            Email = "user@example.com",
            Password = "WrongPassword!"
        };

        var user = new User
        {
            Email = request.Email,
            PasswordHash = "stored_hash",
            Role = UserRole.Guest,
            Status = UserStatus.Active
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _passwordServiceMock
            .Setup(p => p.Verify(request.Password, user.PasswordHash))
            .Returns(false);

        Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _service.LoginAsync(request));
    }

    [Test]
    public async Task LoginAsync_ValidCredentials_ReturnsAuthResponseWithToken()
    {
        var request = new LoginRequestDto
        {
            Email = "user@example.com",
            Password = "CorrectPassword123!"
        };

        var user = new User
        {
            Email = request.Email,
            PasswordHash = "stored_hash",
            Role = UserRole.Guest,
            Status = UserStatus.Active
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _passwordServiceMock
            .Setup(p => p.Verify(request.Password, user.PasswordHash))
            .Returns(true);

        _tokenServiceMock
            .Setup(j => j.GenerateToken(user))
            .Returns("jwt_token");

        _refreshTokenRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<RefreshToken>()))
            .Returns(Task.CompletedTask);

        var result = await _service.LoginAsync(request);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Token, Is.EqualTo("jwt_token"));
        Assert.That(result.Role, Is.EqualTo("Guest"));
    }

    [Test]
    public async Task RegisterAsync_ValidRequest_CreatesUser()
    {
        var request = new RegisterRequestDto
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Password = "Password123!",
            PhoneNumber = "1234567890"
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        _passwordServiceMock
            .Setup(p => p.Hash(request.Password))
            .Returns("hashed_password");

        var result = await _service.RegisterAsync(request);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Email, Is.EqualTo(request.Email));
        Assert.That(result.FirstName, Is.EqualTo("John"));
        Assert.That(result.Role, Is.EqualTo("Guest"));
        _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
    }

    [Test]
    public async Task RegisterAsync_WithAdminRole_CreatesAdminUser()
    {
        var request = new RegisterRequestDto
        {
            FirstName = "Admin",
            LastName = "User",
            Email = "admin@example.com",
            Password = "AdminPassword123!",
            Role = UserRole.Admin
        };

        _userRepositoryMock
            .Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        _passwordServiceMock
            .Setup(p => p.Hash(request.Password))
            .Returns("hashed_password");

        var result = await _service.RegisterAsync(request);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Role, Is.EqualTo("Admin"));
    }

    [Test]
    public async Task UpdateUserRoleAsync_ValidRole_UpdatesRole()
    {
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "guest@example.com",
            Role = UserRole.Guest
        };

        _userRepositoryMock
            .Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        var result = await _service.UpdateUserRoleAsync(userId, "Admin");

        Assert.That(result.Role, Is.EqualTo("Admin"));
        _userRepositoryMock.Verify(r => r.Update(It.IsAny<User>()), Times.Once);
    }
}
