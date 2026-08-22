using StayEasy.Identity.Application.Models;

namespace StayEasy.Identity.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetAllAsync(int page, int pageSize);
    Task<int> CountAsync();
    Task AddAsync(User user);
    void Update(User user);
    Task SaveChangesAsync();
}

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<RefreshToken?> GetActiveByUserIdAsync(Guid userId);
    Task AddAsync(RefreshToken token);
    void Update(RefreshToken token);
    Task SaveChangesAsync();
}
