using Microsoft.EntityFrameworkCore;
using StayEasy.Catalog.Application.Interfaces;
using StayEasy.Catalog.Application.Models;
using StayEasy.Catalog.Infrastructure.Data;
using StayEasy.Shared.Contracts;

namespace StayEasy.Catalog.Infrastructure.Repositories;

public class HotelRepository : IHotelRepository
{
    private readonly CatalogDbContext _context;

    public HotelRepository(CatalogDbContext context) => _context = context;

    public async Task<Hotel?> GetByIdAsync(Guid id) =>
        await _context.Hotels
            .Include(h => h.RoomTypes.Where(r => r.IsActive))
            .Include(h => h.HotelAmenities).ThenInclude(ha => ha.Amenity)
            .FirstOrDefaultAsync(h => h.Id == id);

    public async Task<IEnumerable<Hotel>> GetAllAsync(
        string? city, string? country, int? starRating, decimal? minPrice, decimal? maxPrice)
    {
        var query = _context.Hotels.Where(h => h.IsActive).AsQueryable();

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(h => h.City.Contains(city));
        if (!string.IsNullOrWhiteSpace(country))
            query = query.Where(h => h.Country.Contains(country));
        if (starRating.HasValue)
            query = query.Where(h => h.StarRating == starRating.Value);
        if (minPrice.HasValue)
            query = query.Where(h => h.RoomTypes.Any(r => r.PricePerNight >= minPrice.Value));
        if (maxPrice.HasValue)
            query = query.Where(h => h.RoomTypes.Any(r => r.PricePerNight <= maxPrice.Value));

        return await query.Include(h => h.RoomTypes).ToListAsync();
    }

    public async Task<IEnumerable<Hotel>> GetFeaturedAsync() =>
        await _context.Hotels.Where(h => h.IsActive && h.IsFeatured).ToListAsync();

    public async Task AddAsync(Hotel hotel) => await _context.Hotels.AddAsync(hotel);

    public void Update(Hotel hotel)
    {
        hotel.UpdatedAt = DateTime.UtcNow;
        if (_context.Entry(hotel).State == EntityState.Detached)
        {
            _context.Hotels.Update(hotel);
        }
    }

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}

public class RoomTypeRepository : IRoomTypeRepository
{
    private readonly CatalogDbContext _context;

    public RoomTypeRepository(CatalogDbContext context) => _context = context;

    public async Task<RoomType?> GetByIdAsync(Guid id) =>
        await _context.RoomTypes.Include(r => r.Hotel).FirstOrDefaultAsync(r => r.Id == id);

    public async Task<IEnumerable<RoomType>> GetByHotelIdAsync(Guid hotelId) =>
        await _context.RoomTypes.Where(r => r.HotelId == hotelId && r.IsActive).ToListAsync();

    public async Task AddAsync(RoomType roomType) =>
        await _context.RoomTypes.AddAsync(roomType);

    public void Update(RoomType roomType)
    {
        roomType.UpdatedAt = DateTime.UtcNow;
        if (_context.Entry(roomType).State == EntityState.Detached)
        {
            _context.RoomTypes.Update(roomType);
        }
    }

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}

public class AvailabilityRepository : IAvailabilityRepository
{
    private readonly CatalogDbContext _context;

    public AvailabilityRepository(CatalogDbContext context) => _context = context;

    public async Task<Availability?> GetAsync(Guid roomTypeId, DateOnly date) =>
        await _context.Availabilities
            .FirstOrDefaultAsync(a => a.RoomTypeId == roomTypeId && a.Date == date);

    public async Task<IEnumerable<Availability>> GetByRoomTypeAsync(
        Guid roomTypeId, DateOnly checkIn, DateOnly checkOut) =>
        await _context.Availabilities
            .Where(a => a.RoomTypeId == roomTypeId && a.Date >= checkIn && a.Date < checkOut)
            .ToListAsync();

    public async Task<RoomAvailabilityDto> GetAvailabilityAsync(
        Guid roomTypeId, DateOnly checkIn, DateOnly checkOut)
    {
        var records = await GetByRoomTypeAsync(roomTypeId, checkIn, checkOut);
        var minCount = records.Any() ? records.Min(a => a.AvailableCount) : 0;
        return new RoomAvailabilityDto
        {
            RoomTypeId = roomTypeId,
            Date = checkIn,
            AvailableCount = minCount
        };
    }

    public async Task DecrementAsync(Guid roomTypeId, DateOnly date, int count = 1)
    {
        var record = await GetAsync(roomTypeId, date)
            ?? throw new KeyNotFoundException($"Availability record not found for room {roomTypeId} on {date}.");
        if (record.AvailableCount < count)
            throw new InvalidOperationException($"Insufficient availability for room {roomTypeId} on {date}.");
        record.AvailableCount -= count;
        if (_context.Entry(record).State == EntityState.Detached)
        {
            _context.Availabilities.Update(record);
        }
    }

    public async Task AddAsync(Availability availability) =>
        await _context.Availabilities.AddAsync(availability);

    public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
}

public class DestinationRepository : IDestinationRepository
{
    private readonly CatalogDbContext _context;

    public DestinationRepository(CatalogDbContext context) => _context = context;

    public async Task<IEnumerable<Destination>> GetAllAsync() =>
        await _context.Destinations.ToListAsync();
}
