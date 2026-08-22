using System.ComponentModel.DataAnnotations;

namespace StayEasy.Catalog.Application.DTOs;

public class HotelDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int StarRating { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public decimal MinPricePerNight { get; set; }
}

public class HotelDetailDto : HotelDto
{
    public List<RoomTypeDto> RoomTypes { get; set; } = new();
    public List<string> Amenities { get; set; } = new();
}

public class CreateHotelDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string City { get; set; } = string.Empty;

    [Required]
    public string Country { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    [Range(1, 5)]
    public int StarRating { get; set; }

    public bool IsFeatured { get; set; } = false;
    public List<Guid>? AmenityIds { get; set; }
}

public class UpdateHotelDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string City { get; set; } = string.Empty;

    [Required]
    public string Country { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    [Range(1, 5)]
    public int StarRating { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; } = false;
}

public class RoomTypeDto
{
    public Guid Id { get; set; }
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int MaxGuests { get; set; }
    public decimal PricePerNight { get; set; }
    public int TotalRooms { get; set; }
    public bool IsActive { get; set; }
}

public class CreateRoomTypeDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(1, 20)]
    public int MaxGuests { get; set; }

    [Range(0.01, 100000.0)]
    public decimal PricePerNight { get; set; }

    [Range(1, 1000)]
    public int TotalRooms { get; set; }
}

public class UpdateRoomTypeDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(1, 20)]
    public int MaxGuests { get; set; }

    [Range(0.01, 100000.0)]
    public decimal PricePerNight { get; set; }

    [Range(1, 1000)]
    public int TotalRooms { get; set; }

    public bool IsActive { get; set; } = true;
}

public class DestinationDto
{
    public Guid Id { get; set; }
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
