using StayEasy.Shared.Kernel;

namespace StayEasy.Catalog.Application.Models;

public class Hotel : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int StarRating { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; } = false;

    public ICollection<RoomType> RoomTypes { get; set; } = new List<RoomType>();
    public ICollection<HotelAmenity> HotelAmenities { get; set; } = new List<HotelAmenity>();
}

public class RoomType : BaseEntity
{
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int MaxGuests { get; set; }
    public decimal PricePerNight { get; set; }
    public int TotalRooms { get; set; }
    public bool IsActive { get; set; } = true;

    public Hotel? Hotel { get; set; }
    public ICollection<Availability> Availabilities { get; set; } = new List<Availability>();
}

public class Availability : BaseEntity
{
    public Guid RoomTypeId { get; set; }
    public DateOnly Date { get; set; }
    public int AvailableCount { get; set; }

    public RoomType? RoomType { get; set; }
}

public class Amenity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public ICollection<HotelAmenity> HotelAmenities { get; set; } = new List<HotelAmenity>();
}

public class HotelAmenity
{
    public Guid HotelId { get; set; }
    public Guid AmenityId { get; set; }

    public Hotel? Hotel { get; set; }
    public Amenity? Amenity { get; set; }
}

public class Destination : BaseEntity
{
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
