using StayEasy.Booking.Application.Models;

namespace StayEasy.Booking.Application.Interfaces;

public interface IBookingRepository
{
    Task<Booking.Application.Models.Booking?> GetByIdAsync(Guid id);
    Task<IEnumerable<Booking.Application.Models.Booking>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<Booking.Application.Models.Booking>> GetAllAsync(int page, int pageSize);
    Task<IEnumerable<Booking.Application.Models.Booking>> GetRecentAsync(int count = 10);
    Task<int> CountAsync();
    Task AddAsync(Booking.Application.Models.Booking booking);
    Task AddPaymentAsync(Payment payment);
    void Update(Booking.Application.Models.Booking booking);
    Task SaveChangesAsync();
}

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(Guid userId);
    Task AddAsync(Cart cart);
    Task AddCartItemAsync(CartItem item);
    void RemoveItem(CartItem item);
    Task SaveChangesAsync();
}

public interface IItineraryRepository
{
    Task<Itinerary?> GetByIdAsync(Guid id);
    Task<IEnumerable<Itinerary>> GetByUserIdAsync(Guid userId);
    Task AddAsync(Itinerary itinerary);
    void Update(Itinerary itinerary);
    void Delete(Itinerary itinerary);
    Task SaveChangesAsync();
}
