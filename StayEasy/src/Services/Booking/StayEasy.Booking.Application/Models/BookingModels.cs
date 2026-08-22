using StayEasy.Shared.Kernel;

namespace StayEasy.Booking.Application.Models;

public enum BookingStatus
{
    DRAFT_CART = 0,
    CHECKOUT_INITIATED = 1,
    PAYMENT_PENDING = 2,
    CONFIRMED = 3,
    CHECKED_IN = 4,
    CHECKED_OUT = 5,
    COMPLETED = 6,
    PAYMENT_FAILED = 8,
    CANCELLED = 9,
    REFUND_REQUESTED = 10,
    REFUNDED = 11
}

public enum PaymentStatus
{
    Pending = 0,
    Success = 1,
    Failed = 2
}

public class Booking : BaseEntity
{
    public Guid UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.DRAFT_CART;
    public bool IsRefundEligible { get; set; } = false;

    public ICollection<BookingItem> Items { get; set; } = new List<BookingItem>();
    public GuestDetail? GuestDetail { get; set; }
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<Itinerary> Itineraries { get; set; } = new List<Itinerary>();
}

public class BookingItem : BaseEntity
{
    public Guid BookingId { get; set; }
    public Guid RoomTypeId { get; set; }
    public Guid HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int Guests { get; set; }
    public decimal PricePerNight { get; set; }
    public int Nights { get; set; }

    public Booking? Booking { get; set; }
}

public class Cart : BaseEntity
{
    public Guid UserId { get; set; }
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}

public class CartItem : BaseEntity
{
    public Guid CartId { get; set; }
    public Guid RoomTypeId { get; set; }
    public Guid HotelId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int Guests { get; set; }
    public decimal PricePerNight { get; set; }

    public Cart? Cart { get; set; }
}

public class GuestDetail : BaseEntity
{
    public Guid BookingId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;

    public Booking? Booking { get; set; }
}

public class Payment : BaseEntity
{
    public Guid BookingId { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string TransactionId { get; set; } = string.Empty;

    public Booking? Booking { get; set; }
}

public class Itinerary : BaseEntity
{
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    public ICollection<ItineraryActivity> Activities { get; set; } = new List<ItineraryActivity>();
    public Booking? Booking { get; set; }
}

public class ItineraryActivity : BaseEntity
{
    public Guid ItineraryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly ActivityDate { get; set; }
    public TimeOnly ActivityTime { get; set; }

    public Itinerary? Itinerary { get; set; }
}
