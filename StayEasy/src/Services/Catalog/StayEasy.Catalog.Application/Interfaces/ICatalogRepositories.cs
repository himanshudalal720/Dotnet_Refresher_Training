using StayEasy.Catalog.Application.Models;
using StayEasy.Shared.Contracts;

namespace StayEasy.Catalog.Application.Interfaces;

public interface IHotelRepository
{
    Task<Hotel?> GetByIdAsync(Guid id);
    Task<IEnumerable<Hotel>> GetAllAsync(string? city, string? country, int? starRating, decimal? minPrice, decimal? maxPrice);
    Task<IEnumerable<Hotel>> GetFeaturedAsync();
    Task AddAsync(Hotel hotel);
    void Update(Hotel hotel);
    Task SaveChangesAsync();
}

public interface IRoomTypeRepository
{
    Task<RoomType?> GetByIdAsync(Guid id);
    Task<IEnumerable<RoomType>> GetByHotelIdAsync(Guid hotelId);
    Task AddAsync(RoomType roomType);
    void Update(RoomType roomType);
    Task SaveChangesAsync();
}

public interface IAvailabilityRepository
{
    Task<Availability?> GetAsync(Guid roomTypeId, DateOnly date);
    Task<IEnumerable<Availability>> GetByRoomTypeAsync(Guid roomTypeId, DateOnly checkIn, DateOnly checkOut);
    Task<RoomAvailabilityDto> GetAvailabilityAsync(Guid roomTypeId, DateOnly checkIn, DateOnly checkOut);
    Task DecrementAsync(Guid roomTypeId, DateOnly date, int count = 1);
    Task AddAsync(Availability availability);
    Task SaveChangesAsync();
}

public interface IDestinationRepository
{
    Task<IEnumerable<Destination>> GetAllAsync();
}
