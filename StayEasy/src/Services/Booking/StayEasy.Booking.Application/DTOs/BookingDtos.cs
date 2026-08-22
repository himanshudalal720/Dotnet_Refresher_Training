using System.ComponentModel.DataAnnotations;

namespace StayEasy.Booking.Application.DTOs;

public class CartDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public List<CartItemDto> Items { get; set; } = new();
    public decimal TotalAmount => Items.Sum(i => i.PricePerNight);
}

public class CartItemDto
{
    public Guid Id { get; set; }
    public Guid RoomTypeId { get; set; }
    public Guid HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int Guests { get; set; }
    public decimal PricePerNight { get; set; }
}

public class AddToCartDto
{
    [Required]
    public Guid RoomTypeId { get; set; }

    [Required]
    public Guid HotelId { get; set; }

    [Required]
    public string HotelName { get; set; } = string.Empty;

    [Required]
    public string RoomTypeName { get; set; } = string.Empty;

    [Required]
    public DateOnly CheckIn { get; set; }

    [Required]
    public DateOnly CheckOut { get; set; }

    [Range(1, 20)]
    public int Guests { get; set; }

    [Range(0.01, 100000.0)]
    public decimal PricePerNight { get; set; }
}

public class CheckoutDto
{
    [Required]
    public List<Guid> CartItemIds { get; set; } = new();

    [Required]
    public GuestDetailDto GuestDetail { get; set; } = new();
}

public class GuestDetailDto
{
    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;
}

public class SimulatePaymentDto
{
    [Required]
    public Guid BookingId { get; set; }

    [Required]
    public string Method { get; set; } = "CreditCard";

    public bool ShouldSucceed { get; set; } = true;
}

public class BookingDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsRefundEligible { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<BookingItemDto> Items { get; set; } = new();
    public GuestDetailDto? GuestDetail { get; set; }
}

public class BookingItemDto
{
    public Guid Id { get; set; }
    public Guid RoomTypeId { get; set; }
    public Guid HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int Guests { get; set; }
    public decimal PricePerNight { get; set; }
    public int Nights { get; set; }
}

public class ItineraryDto
{
    public Guid Id { get; set; }
    public Guid BookingId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public List<ItineraryActivityDto> Activities { get; set; } = new();
}

public class ItineraryActivityDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly ActivityDate { get; set; }
    public TimeOnly ActivityTime { get; set; }
}

public class CreateItineraryDto
{
    [Required]
    public Guid BookingId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;
}

public class UpdateItineraryDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;
}

// Admin DTOs
public class DashboardSummaryDto
{
    public int TotalBookings { get; set; }
    public decimal TotalRevenue { get; set; }
    public double OccupancyRate { get; set; }
    public int PendingRefunds { get; set; }
}

public class OccupancyReportDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public double OccupancyRate { get; set; }
}

public class RevenueReportDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class CancellationReportDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalCancellations { get; set; }
}
