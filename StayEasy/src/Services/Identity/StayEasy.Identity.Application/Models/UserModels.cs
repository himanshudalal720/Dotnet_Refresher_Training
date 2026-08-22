using StayEasy.Shared.Kernel;

namespace StayEasy.Identity.Application.Models;

public enum UserRole
{
    Guest = 0,
    Admin = 1
}

public enum UserStatus
{
    Active = 0,
    Inactive = 1
}

public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public UserRole Role { get; set; } = UserRole.Guest;
    public UserStatus Status { get; set; } = UserStatus.Active;
}

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; } = false;

    public User? User { get; set; }
}
