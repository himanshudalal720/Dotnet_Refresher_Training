using Microsoft.EntityFrameworkCore;
using StayEasy.Booking.Application.Interfaces;
using StayEasy.Booking.Application.Models;
using StayEasy.Booking.Infrastructure.Data;

namespace StayEasy.Booking.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly BookingDbContext _context;

    public BookingRepository(BookingDbContext context) => _context = context;

    public async Task<Booking.Application.Models.Booking?> GetByIdAsync(Guid id) =>
        await _context.Bookings
            .Include(b => b.Items)
            .Include(b => b.GuestDetail)
            .Include(b => b.Payments)
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<Booking.Application.Models.Booking>> GetByUserIdAsync(Guid userId) =>
        await _context.Bookings
            .Include(b => b.Items)
            .Include(b => b.GuestDetail)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Booking.Application.Models.Booking>> GetAllAsync(int page, int pageSize) =>
        await _context.Bookings
            .Include(b => b.Items)
            .Include(b => b.GuestDetail)
            .OrderByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<IEnumerable<Booking.Application.Models.Booking>> GetRecentAsync(int count = 10) =>
        await _context.Bookings
            .Include(b => b.Items)
            .Include(b => b.GuestDetail)
            .OrderByDescending(b => b.CreatedAt)
            .Take(count)
            .ToListAsync();

    public async Task<int> CountAsync() => await _context.Bookings.CountAsync();

    public async Task AddAsync(Booking.Application.Models.Booking booking) =>
        await _context.Bookings.AddAsync(booking);

    public async Task AddPaymentAsync(Payment payment) =>
        await _context.Payments.AddAsync(payment);

    public void Update(Booking.Application.Models.Booking booking)
    {
        booking.UpdatedAt = DateTime.UtcNow;
        if (_context.Entry(booking).State == EntityState.Detached)
        {
            _context.Bookings.Update(booking);
        }
    }

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}

public class CartRepository : ICartRepository
{
    private readonly BookingDbContext _context;

    public CartRepository(BookingDbContext context) => _context = context;

    public async Task<Cart?> GetByUserIdAsync(Guid userId) =>
        await _context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.UserId == userId);

    public async Task AddAsync(Cart cart) =>
        await _context.Carts.AddAsync(cart);

    public async Task AddCartItemAsync(CartItem item) =>
        await _context.CartItems.AddAsync(item);

    public void RemoveItem(CartItem item) =>
        _context.CartItems.Remove(item);

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}

public class ItineraryRepository : IItineraryRepository
{
    private readonly BookingDbContext _context;

    public ItineraryRepository(BookingDbContext context) => _context = context;

    public async Task<Itinerary?> GetByIdAsync(Guid id) =>
        await _context.Itineraries
            .Include(i => i.Activities)
            .FirstOrDefaultAsync(i => i.Id == id);

    public async Task<IEnumerable<Itinerary>> GetByUserIdAsync(Guid userId) =>
        await _context.Itineraries
            .Include(i => i.Activities)
            .Where(i => i.UserId == userId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

    public async Task AddAsync(Itinerary itinerary) =>
        await _context.Itineraries.AddAsync(itinerary);

    public void Update(Itinerary itinerary)
    {
        itinerary.UpdatedAt = DateTime.UtcNow;
        if (_context.Entry(itinerary).State == EntityState.Detached)
        {
            _context.Itineraries.Update(itinerary);
        }
    }

    public void Delete(Itinerary itinerary) =>
        _context.Itineraries.Remove(itinerary);

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}
