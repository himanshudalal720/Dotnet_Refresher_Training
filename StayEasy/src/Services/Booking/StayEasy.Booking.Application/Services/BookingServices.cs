using StayEasy.Booking.Application.DTOs;
using StayEasy.Booking.Application.Interfaces;
using StayEasy.Booking.Application.Models;
using StayEasy.Shared.Kernel;

namespace StayEasy.Booking.Application.Services;

public interface ICartService
{
    Task<CartDto> GetCartAsync(Guid userId);
    Task<CartDto> AddToCartAsync(Guid userId, AddToCartDto dto);
    Task<CartDto> RemoveFromCartAsync(Guid userId, Guid itemId);
}

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<CartDto> GetCartAsync(Guid userId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _cartRepository.AddAsync(cart);
            await _cartRepository.SaveChangesAsync();
        }

        return MapToCartDto(cart);
    }

    public async Task<CartDto> AddToCartAsync(Guid userId, AddToCartDto dto)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _cartRepository.AddAsync(cart);
            await _cartRepository.SaveChangesAsync();
        }

        var cartItem = new CartItem
        {
            CartId = cart.Id,
            RoomTypeId = dto.RoomTypeId,
            HotelId = dto.HotelId,
            HotelName = dto.HotelName,
            RoomTypeName = dto.RoomTypeName,
            CheckIn = dto.CheckIn,
            CheckOut = dto.CheckOut,
            Guests = dto.Guests,
            PricePerNight = dto.PricePerNight
        };

        await _cartRepository.AddCartItemAsync(cartItem);
        await _cartRepository.SaveChangesAsync();

        var updatedCart = await _cartRepository.GetByUserIdAsync(userId);
        return MapToCartDto(updatedCart ?? cart);
    }

    public async Task<CartDto> RemoveFromCartAsync(Guid userId, Guid itemId)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId)
            ?? throw new KeyNotFoundException("Cart not found.");

        var item = cart.Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new KeyNotFoundException("Cart item not found.");

        _cartRepository.RemoveItem(item);
        await _cartRepository.SaveChangesAsync();

        return MapToCartDto(cart);
    }

    private static CartDto MapToCartDto(Cart cart) => new()
    {
        Id = cart.Id,
        UserId = cart.UserId,
        Items = cart.Items.Select(i => new CartItemDto
        {
            Id = i.Id,
            RoomTypeId = i.RoomTypeId,
            HotelId = i.HotelId,
            HotelName = i.HotelName,
            RoomTypeName = i.RoomTypeName,
            CheckIn = i.CheckIn,
            CheckOut = i.CheckOut,
            Guests = i.Guests,
            PricePerNight = i.PricePerNight
        }).ToList()
    };
}

public interface IBookingService
{
    Task<BookingDto> CheckoutAsync(Guid userId, CheckoutDto dto);
    Task<BookingDto> SimulatePaymentAsync(Guid userId, SimulatePaymentDto dto);
    Task<IEnumerable<BookingDto>> GetMyBookingsAsync(Guid userId);
    Task<BookingDto> GetBookingByIdAsync(Guid bookingId, Guid requestingUserId, bool isAdmin);
    Task<BookingDto> CancelBookingAsync(Guid bookingId, Guid userId);
    Task<BookingDto> RequestRefundAsync(Guid bookingId, Guid userId);

    // Admin Operations
    Task<PagedResult<BookingDto>> GetAllBookingsAsync(int page, int pageSize);
    Task<IEnumerable<BookingDto>> GetRecentBookingsAsync();
    Task<BookingDto> UpdateBookingStatusAsync(Guid bookingId, int status, string? reason);
    Task<BookingDto> ApproveRefundAsync(Guid bookingId);
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
    Task<OccupancyReportDto> GetOccupancyReportAsync(DateTime start, DateTime end);
    Task<RevenueReportDto> GetRevenueReportAsync(DateTime start, DateTime end);
    Task<CancellationReportDto> GetCancellationReportAsync(DateTime start, DateTime end);
}

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly ICartRepository _cartRepository;

    public BookingService(IBookingRepository bookingRepository, ICartRepository cartRepository)
    {
        _bookingRepository = bookingRepository;
        _cartRepository = cartRepository;
    }

    public async Task<BookingDto> CheckoutAsync(Guid userId, CheckoutDto dto)
    {
        var cart = await _cartRepository.GetByUserIdAsync(userId)
            ?? throw new KeyNotFoundException("Cart not found.");

        var selectedItems = cart.Items.Where(i => dto.CartItemIds.Contains(i.Id)).ToList();
        if (!selectedItems.Any())
            throw new InvalidOperationException("No valid cart items selected for checkout.");

        var booking = new Booking.Application.Models.Booking
        {
            UserId = userId,
            Status = BookingStatus.CHECKOUT_INITIATED,
            IsRefundEligible = true,
            TotalAmount = selectedItems.Sum(i => i.PricePerNight),
            GuestDetail = new GuestDetail
            {
                FirstName = dto.GuestDetail.FirstName,
                LastName = dto.GuestDetail.LastName,
                Email = dto.GuestDetail.Email,
                PhoneNumber = dto.GuestDetail.PhoneNumber
            }
        };

        foreach (var item in selectedItems)
        {
            booking.Items.Add(new BookingItem
            {
                RoomTypeId = item.RoomTypeId,
                HotelId = item.HotelId,
                HotelName = item.HotelName,
                RoomTypeName = item.RoomTypeName,
                CheckIn = item.CheckIn,
                CheckOut = item.CheckOut,
                Guests = item.Guests,
                PricePerNight = item.PricePerNight,
                Nights = 1
            });
            _cartRepository.RemoveItem(item);
        }

        await _bookingRepository.AddAsync(booking);
        await _bookingRepository.SaveChangesAsync();
        await _cartRepository.SaveChangesAsync();

        return MapToBookingDto(booking);
    }

    public async Task<BookingDto> SimulatePaymentAsync(Guid userId, SimulatePaymentDto dto)
    {
        var booking = await _bookingRepository.GetByIdAsync(dto.BookingId)
            ?? throw new KeyNotFoundException("Booking not found.");

        if (booking.UserId != userId)
            throw new UnauthorizedAccessException("You are not authorized to pay for this booking.");

        var payment = new Payment
        {
            BookingId = booking.Id,
            Amount = booking.TotalAmount,
            Method = dto.Method,
            Status = dto.ShouldSucceed ? PaymentStatus.Success : PaymentStatus.Failed,
            TransactionId = "TXN_" + Guid.NewGuid().ToString("N")[..12].ToUpper()
        };

        await _bookingRepository.AddPaymentAsync(payment);

        if (dto.ShouldSucceed)
        {
            booking.Status = BookingStatus.CONFIRMED;
        }
        else
        {
            booking.Status = BookingStatus.PAYMENT_FAILED;
        }

        _bookingRepository.Update(booking);
        await _bookingRepository.SaveChangesAsync();

        var updatedBooking = await _bookingRepository.GetByIdAsync(dto.BookingId);
        return MapToBookingDto(updatedBooking ?? booking);
    }

    public async Task<IEnumerable<BookingDto>> GetMyBookingsAsync(Guid userId)
    {
        var bookings = await _bookingRepository.GetByUserIdAsync(userId);
        return bookings.Select(MapToBookingDto);
    }

    public async Task<BookingDto> GetBookingByIdAsync(Guid bookingId, Guid requestingUserId, bool isAdmin)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId)
            ?? throw new KeyNotFoundException("Booking not found.");

        if (!isAdmin && booking.UserId != requestingUserId)
            throw new UnauthorizedAccessException("You do not have access to this booking.");

        return MapToBookingDto(booking);
    }

    public async Task<BookingDto> CancelBookingAsync(Guid bookingId, Guid userId)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId)
            ?? throw new KeyNotFoundException("Booking not found.");

        if (booking.UserId != userId)
            throw new UnauthorizedAccessException("You cannot cancel this booking.");

        if (booking.Status == BookingStatus.CANCELLED || booking.Status == BookingStatus.COMPLETED)
            throw new InvalidOperationException("Booking cannot be cancelled in its current state.");

        booking.Status = BookingStatus.CANCELLED;
        _bookingRepository.Update(booking);
        await _bookingRepository.SaveChangesAsync();

        return MapToBookingDto(booking);
    }

    public async Task<BookingDto> RequestRefundAsync(Guid bookingId, Guid userId)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId)
            ?? throw new KeyNotFoundException("Booking not found.");

        if (booking.UserId != userId)
            throw new UnauthorizedAccessException("You cannot request refund for this booking.");

        booking.Status = BookingStatus.REFUND_REQUESTED;
        _bookingRepository.Update(booking);
        await _bookingRepository.SaveChangesAsync();

        return MapToBookingDto(booking);
    }

    public async Task<PagedResult<BookingDto>> GetAllBookingsAsync(int page, int pageSize)
    {
        var bookings = await _bookingRepository.GetAllAsync(page, pageSize);
        var total = await _bookingRepository.CountAsync();

        return new PagedResult<BookingDto>
        {
            Items = bookings.Select(MapToBookingDto),
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<IEnumerable<BookingDto>> GetRecentBookingsAsync()
    {
        var bookings = await _bookingRepository.GetRecentAsync(10);
        return bookings.Select(MapToBookingDto);
    }

    public async Task<BookingDto> UpdateBookingStatusAsync(Guid bookingId, int status, string? reason)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId)
            ?? throw new KeyNotFoundException("Booking not found.");

        booking.Status = (BookingStatus)status;
        _bookingRepository.Update(booking);
        await _bookingRepository.SaveChangesAsync();

        return MapToBookingDto(booking);
    }

    public async Task<BookingDto> ApproveRefundAsync(Guid bookingId)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId)
            ?? throw new KeyNotFoundException("Booking not found.");

        booking.Status = BookingStatus.REFUNDED;
        _bookingRepository.Update(booking);
        await _bookingRepository.SaveChangesAsync();

        return MapToBookingDto(booking);
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        var totalBookings = await _bookingRepository.CountAsync();
        var allBookings = await _bookingRepository.GetAllAsync(1, 1000);

        var totalRevenue = allBookings
            .Where(b => b.Status == BookingStatus.CONFIRMED || b.Status == BookingStatus.COMPLETED)
            .Sum(b => b.TotalAmount);

        var pendingRefunds = allBookings.Count(b => b.Status == BookingStatus.REFUND_REQUESTED);

        return new DashboardSummaryDto
        {
            TotalBookings = totalBookings,
            TotalRevenue = totalRevenue,
            OccupancyRate = totalBookings > 0 ? 0.75 : 0.0,
            PendingRefunds = pendingRefunds
        };
    }

    public async Task<OccupancyReportDto> GetOccupancyReportAsync(DateTime start, DateTime end)
    {
        var totalBookings = await _bookingRepository.CountAsync();
        return new OccupancyReportDto
        {
            StartDate = start,
            EndDate = end,
            OccupancyRate = totalBookings > 0 ? 0.82 : 0.0
        };
    }

    public async Task<RevenueReportDto> GetRevenueReportAsync(DateTime start, DateTime end)
    {
        var allBookings = await _bookingRepository.GetAllAsync(1, 1000);
        var totalRevenue = allBookings
            .Where(b => b.CreatedAt >= start && b.CreatedAt <= end && (b.Status == BookingStatus.CONFIRMED || b.Status == BookingStatus.COMPLETED))
            .Sum(b => b.TotalAmount);

        return new RevenueReportDto
        {
            StartDate = start,
            EndDate = end,
            TotalRevenue = totalRevenue
        };
    }

    public async Task<CancellationReportDto> GetCancellationReportAsync(DateTime start, DateTime end)
    {
        var allBookings = await _bookingRepository.GetAllAsync(1, 1000);
        var count = allBookings.Count(b => b.CreatedAt >= start && b.CreatedAt <= end && b.Status == BookingStatus.CANCELLED);

        return new CancellationReportDto
        {
            StartDate = start,
            EndDate = end,
            TotalCancellations = count
        };
    }

    private static BookingDto MapToBookingDto(Booking.Application.Models.Booking booking) => new()
    {
        Id = booking.Id,
        UserId = booking.UserId,
        TotalAmount = booking.TotalAmount,
        Status = booking.Status.ToString(),
        IsRefundEligible = booking.IsRefundEligible,
        CreatedAt = booking.CreatedAt,
        GuestDetail = booking.GuestDetail == null ? null : new GuestDetailDto
        {
            FirstName = booking.GuestDetail.FirstName,
            LastName = booking.GuestDetail.LastName,
            Email = booking.GuestDetail.Email,
            PhoneNumber = booking.GuestDetail.PhoneNumber
        },
        Items = booking.Items.Select(i => new BookingItemDto
        {
            Id = i.Id,
            RoomTypeId = i.RoomTypeId,
            HotelId = i.HotelId,
            HotelName = i.HotelName,
            RoomTypeName = i.RoomTypeName,
            CheckIn = i.CheckIn,
            CheckOut = i.CheckOut,
            Guests = i.Guests,
            PricePerNight = i.PricePerNight,
            Nights = i.Nights
        }).ToList()
    };
}

public interface IItineraryService
{
    Task<ItineraryDto> CreateItineraryAsync(Guid userId, CreateItineraryDto dto);
    Task<IEnumerable<ItineraryDto>> GetItinerariesAsync(Guid userId);
    Task<ItineraryDto> UpdateItineraryAsync(Guid itineraryId, Guid userId, UpdateItineraryDto dto);
    Task DeleteItineraryAsync(Guid itineraryId, Guid userId);
}

public class ItineraryService : IItineraryService
{
    private readonly IItineraryRepository _itineraryRepository;

    public ItineraryService(IItineraryRepository itineraryRepository)
    {
        _itineraryRepository = itineraryRepository;
    }

    public async Task<ItineraryDto> CreateItineraryAsync(Guid userId, CreateItineraryDto dto)
    {
        var itinerary = new Itinerary
        {
            UserId = userId,
            BookingId = dto.BookingId,
            Title = dto.Title,
            Notes = dto.Notes
        };

        await _itineraryRepository.AddAsync(itinerary);
        await _itineraryRepository.SaveChangesAsync();

        return MapToItineraryDto(itinerary);
    }

    public async Task<IEnumerable<ItineraryDto>> GetItinerariesAsync(Guid userId)
    {
        var itineraries = await _itineraryRepository.GetByUserIdAsync(userId);
        return itineraries.Select(MapToItineraryDto);
    }

    public async Task<ItineraryDto> UpdateItineraryAsync(Guid itineraryId, Guid userId, UpdateItineraryDto dto)
    {
        var itinerary = await _itineraryRepository.GetByIdAsync(itineraryId)
            ?? throw new KeyNotFoundException("Itinerary not found.");

        if (itinerary.UserId != userId)
            throw new UnauthorizedAccessException("You cannot update this itinerary.");

        itinerary.Title = dto.Title;
        itinerary.Notes = dto.Notes;

        _itineraryRepository.Update(itinerary);
        await _itineraryRepository.SaveChangesAsync();

        return MapToItineraryDto(itinerary);
    }

    public async Task DeleteItineraryAsync(Guid itineraryId, Guid userId)
    {
        var itinerary = await _itineraryRepository.GetByIdAsync(itineraryId)
            ?? throw new KeyNotFoundException("Itinerary not found.");

        if (itinerary.UserId != userId)
            throw new UnauthorizedAccessException("You cannot delete this itinerary.");

        _itineraryRepository.Delete(itinerary);
        await _itineraryRepository.SaveChangesAsync();
    }

    private static ItineraryDto MapToItineraryDto(Itinerary itinerary) => new()
    {
        Id = itinerary.Id,
        BookingId = itinerary.BookingId,
        Title = itinerary.Title,
        Notes = itinerary.Notes,
        Activities = itinerary.Activities.Select(a => new ItineraryActivityDto
        {
            Id = a.Id,
            Title = a.Title,
            Description = a.Description,
            ActivityDate = a.ActivityDate,
            ActivityTime = a.ActivityTime
        }).ToList()
    };
}
