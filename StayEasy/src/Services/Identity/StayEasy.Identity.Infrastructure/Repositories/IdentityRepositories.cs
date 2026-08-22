using Microsoft.EntityFrameworkCore;
using StayEasy.Identity.Application.Interfaces;
using StayEasy.Identity.Application.Models;
using StayEasy.Identity.Infrastructure.Data;

namespace StayEasy.Identity.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IdentityDbContext _context;

    public UserRepository(IdentityDbContext context) => _context = context;

    public async Task<User?> GetByIdAsync(Guid id) =>
        await _context.Users.FindAsync(id);

    public async Task<User?> GetByEmailAsync(string email) =>
        await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<IEnumerable<User>> GetAllAsync(int page, int pageSize) =>
        await _context.Users
            .OrderBy(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<int> CountAsync() =>
        await _context.Users.CountAsync();

    public async Task AddAsync(User user) =>
        await _context.Users.AddAsync(user);

    public void Update(User user)
    {
        user.UpdatedAt = DateTime.UtcNow;
        _context.Users.Update(user);
    }

    public async Task SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly IdentityDbContext _context;

    public RefreshTokenRepository(IdentityDbContext context) => _context = context;

    public async Task<RefreshToken?> GetByTokenAsync(string token) =>
        await _context.RefreshTokens.FirstOrDefaultAsync(t => t.Token == token);

    public async Task<RefreshToken?> GetActiveByUserIdAsync(Guid userId) =>
        await _context.RefreshTokens
            .FirstOrDefaultAsync(t => t.UserId == userId && !t.IsRevoked && t.ExpiresAt > DateTime.UtcNow);

    public async Task AddAsync(RefreshToken token) =>
        await _context.RefreshTokens.AddAsync(token);

    public void Update(RefreshToken token) =>
        _context.RefreshTokens.Update(token);

    public async Task SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}
