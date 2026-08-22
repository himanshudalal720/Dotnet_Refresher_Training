using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayEasy.Identity.Application.DTOs;
using StayEasy.Identity.Application.Services;

namespace StayEasy.Identity.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IIdentityService _identityService;

    public AuthController(IIdentityService identityService) => _identityService = identityService;

    [HttpPost("signup")]
    public async Task<IActionResult> Signup([FromBody] RegisterRequestDto request)
    {
        var result = await _identityService.RegisterAsync(request);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var result = await _identityService.LoginAsync(request);
        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto request)
    {
        var result = await _identityService.RefreshTokenAsync(request);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userIdClaim = User.FindFirstValue("userId");
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        await _identityService.LogoutAsync(userId);
        return Ok(new { message = "Logged out successfully." });
    }
}

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IIdentityService _identityService;

    public UsersController(IIdentityService identityService) => _identityService = identityService;

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetUserId();
        var result = await _identityService.GetProfileAsync(userId);
        return Ok(result);
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequestDto request)
    {
        var userId = GetUserId();
        var result = await _identityService.UpdateProfileAsync(userId, request);
        return Ok(result);
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirstValue("userId")
            ?? throw new UnauthorizedAccessException("User ID claim is missing.");
        return Guid.Parse(claim);
    }
}

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminUsersController : ControllerBase
{
    private readonly IIdentityService _identityService;

    public AdminUsersController(IIdentityService identityService) => _identityService = identityService;

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _identityService.GetAllUsersAsync(page, pageSize);
        return Ok(result);
    }

    [HttpPut("users/{id:guid}/status")]
    public async Task<IActionResult> UpdateUserStatus(Guid id, [FromBody] UpdateUserStatusRequest request)
    {
        var result = await _identityService.UpdateUserStatusAsync(id, request.Status);
        return Ok(result);
    }

    [HttpPut("users/{id:guid}/role")]
    public async Task<IActionResult> UpdateUserRole(Guid id, [FromBody] UpdateUserRoleRequest request)
    {
        var result = await _identityService.UpdateUserRoleAsync(id, request.Role);
        return Ok(result);
    }
}

public record UpdateUserStatusRequest(string Status);
public record UpdateUserRoleRequest(string Role);
