using StayEasy.Catalog.Application.DTOs;
using StayEasy.Catalog.Application.Interfaces;
using StayEasy.Catalog.Application.Models;

namespace StayEasy.Catalog.Application.Services;

public interface ICatalogService
{
    Task<IEnumerable<HotelDto>> GetHotelsAsync(string? city, string? country, int? starRating, decimal? minPrice, decimal? maxPrice);
    Task<HotelDetailDto> GetHotelByIdAsync(Guid id);
    Task<IEnumerable<RoomTypeDto>> GetRoomsByHotelAsync(Guid hotelId);
    Task<IEnumerable<HotelDto>> GetFeaturedHotelsAsync();
    Task<IEnumerable<DestinationDto>> GetDestinationsAsync();
    Task<HotelDto> CreateHotelAsync(CreateHotelDto dto);
    Task<HotelDto> UpdateHotelAsync(Guid id, UpdateHotelDto dto);
    Task DeleteHotelAsync(Guid id);
    Task<RoomTypeDto> CreateRoomTypeAsync(Guid hotelId, CreateRoomTypeDto dto);
    Task<RoomTypeDto> UpdateRoomTypeAsync(Guid roomTypeId, UpdateRoomTypeDto dto);
}

public class CatalogService : ICatalogService
{
    private readonly IHotelRepository _hotelRepository;
    private readonly IRoomTypeRepository _roomTypeRepository;
    private readonly IDestinationRepository _destinationRepository;

    public CatalogService(
        IHotelRepository hotelRepository,
        IRoomTypeRepository roomTypeRepository,
        IDestinationRepository destinationRepository)
    {
        _hotelRepository = hotelRepository;
        _roomTypeRepository = roomTypeRepository;
        _destinationRepository = destinationRepository;
    }

    public async Task<IEnumerable<HotelDto>> GetHotelsAsync(
        string? city, string? country, int? starRating, decimal? minPrice, decimal? maxPrice)
    {
        var hotels = await _hotelRepository.GetAllAsync(city, country, starRating, minPrice, maxPrice);
        return hotels.Select(MapToHotelDto);
    }

    public async Task<HotelDetailDto> GetHotelByIdAsync(Guid id)
    {
        var hotel = await _hotelRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Hotel with ID {id} was not found.");

        var minPrice = hotel.RoomTypes.Any() ? hotel.RoomTypes.Min(r => r.PricePerNight) : 0m;

        return new HotelDetailDto
        {
            Id = hotel.Id,
            Name = hotel.Name,
            Description = hotel.Description,
            City = hotel.City,
            Country = hotel.Country,
            Address = hotel.Address,
            StarRating = hotel.StarRating,
            IsActive = hotel.IsActive,
            IsFeatured = hotel.IsFeatured,
            MinPricePerNight = minPrice,
            RoomTypes = hotel.RoomTypes.Select(MapToRoomTypeDto).ToList(),
            Amenities = hotel.HotelAmenities.Select(ha => ha.Amenity?.Name ?? string.Empty).Where(n => !string.IsNullOrEmpty(n)).ToList()
        };
    }

    public async Task<IEnumerable<RoomTypeDto>> GetRoomsByHotelAsync(Guid hotelId)
    {
        var rooms = await _roomTypeRepository.GetByHotelIdAsync(hotelId);
        return rooms.Select(MapToRoomTypeDto);
    }

    public async Task<IEnumerable<HotelDto>> GetFeaturedHotelsAsync()
    {
        var hotels = await _hotelRepository.GetFeaturedAsync();
        return hotels.Select(MapToHotelDto);
    }

    public async Task<IEnumerable<DestinationDto>> GetDestinationsAsync()
    {
        var destinations = await _destinationRepository.GetAllAsync();
        return destinations.Select(d => new DestinationDto
        {
            Id = d.Id,
            City = d.City,
            Country = d.Country,
            ImageUrl = d.ImageUrl,
            Description = d.Description
        });
    }

    public async Task<HotelDto> CreateHotelAsync(CreateHotelDto dto)
    {
        var hotel = new Hotel
        {
            Name = dto.Name,
            Description = dto.Description,
            City = dto.City,
            Country = dto.Country,
            Address = dto.Address,
            StarRating = dto.StarRating,
            IsActive = true,
            IsFeatured = dto.IsFeatured
        };

        if (dto.AmenityIds != null)
        {
            foreach (var amenityId in dto.AmenityIds)
            {
                hotel.HotelAmenities.Add(new HotelAmenity { HotelId = hotel.Id, AmenityId = amenityId });
            }
        }

        await _hotelRepository.AddAsync(hotel);
        await _hotelRepository.SaveChangesAsync();

        return MapToHotelDto(hotel);
    }

    public async Task<HotelDto> UpdateHotelAsync(Guid id, UpdateHotelDto dto)
    {
        var hotel = await _hotelRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Hotel with ID {id} not found.");

        hotel.Name = dto.Name;
        hotel.Description = dto.Description;
        hotel.City = dto.City;
        hotel.Country = dto.Country;
        hotel.Address = dto.Address;
        hotel.StarRating = dto.StarRating;
        hotel.IsActive = dto.IsActive;
        hotel.IsFeatured = dto.IsFeatured;

        _hotelRepository.Update(hotel);
        await _hotelRepository.SaveChangesAsync();

        return MapToHotelDto(hotel);
    }

    public async Task DeleteHotelAsync(Guid id)
    {
        var hotel = await _hotelRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Hotel with ID {id} not found.");

        hotel.IsActive = false;
        _hotelRepository.Update(hotel);
        await _hotelRepository.SaveChangesAsync();
    }

    public async Task<RoomTypeDto> CreateRoomTypeAsync(Guid hotelId, CreateRoomTypeDto dto)
    {
        var hotel = await _hotelRepository.GetByIdAsync(hotelId)
            ?? throw new KeyNotFoundException($"Hotel with ID {hotelId} not found.");

        var roomType = new RoomType
        {
            HotelId = hotelId,
            Name = dto.Name,
            Description = dto.Description,
            MaxGuests = dto.MaxGuests,
            PricePerNight = dto.PricePerNight,
            TotalRooms = dto.TotalRooms,
            IsActive = true
        };

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        for (int i = 0; i < 30; i++)
        {
            roomType.Availabilities.Add(new Availability
            {
                RoomTypeId = roomType.Id,
                Date = today.AddDays(i),
                AvailableCount = dto.TotalRooms
            });
        }

        await _roomTypeRepository.AddAsync(roomType);
        await _roomTypeRepository.SaveChangesAsync();

        return MapToRoomTypeDto(roomType);
    }

    public async Task<RoomTypeDto> UpdateRoomTypeAsync(Guid roomTypeId, UpdateRoomTypeDto dto)
    {
        var roomType = await _roomTypeRepository.GetByIdAsync(roomTypeId)
            ?? throw new KeyNotFoundException($"RoomType with ID {roomTypeId} not found.");

        roomType.Name = dto.Name;
        roomType.Description = dto.Description;
        roomType.MaxGuests = dto.MaxGuests;
        roomType.PricePerNight = dto.PricePerNight;
        roomType.TotalRooms = dto.TotalRooms;
        roomType.IsActive = dto.IsActive;

        _roomTypeRepository.Update(roomType);
        await _roomTypeRepository.SaveChangesAsync();

        return MapToRoomTypeDto(roomType);
    }

    private static HotelDto MapToHotelDto(Hotel hotel) => new()
    {
        Id = hotel.Id,
        Name = hotel.Name,
        Description = hotel.Description,
        City = hotel.City,
        Country = hotel.Country,
        Address = hotel.Address,
        StarRating = hotel.StarRating,
        IsActive = hotel.IsActive,
        IsFeatured = hotel.IsFeatured,
        MinPricePerNight = hotel.RoomTypes.Any() ? hotel.RoomTypes.Min(r => r.PricePerNight) : 0m
    };

    private static RoomTypeDto MapToRoomTypeDto(RoomType roomType) => new()
    {
        Id = roomType.Id,
        HotelId = roomType.HotelId,
        Name = roomType.Name,
        Description = roomType.Description,
        MaxGuests = roomType.MaxGuests,
        PricePerNight = roomType.PricePerNight,
        TotalRooms = roomType.TotalRooms,
        IsActive = roomType.IsActive
    };
}
