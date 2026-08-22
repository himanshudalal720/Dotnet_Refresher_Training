using Moq;
using StayEasy.Booking.Application.DTOs;
using StayEasy.Booking.Application.Interfaces;
using StayEasy.Booking.Application.Models;
using StayEasy.Booking.Application.Services;

namespace StayEasy.Booking.UnitTests;

[TestFixture]
public class BookingServiceTests
{
    private Mock<IBookingRepository> _bookingRepositoryMock = null!;
    private Mock<ICartRepository> _cartRepositoryMock = null!;
    private BookingService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _bookingRepositoryMock = new Mock<IBookingRepository>();
        _cartRepositoryMock = new Mock<ICartRepository>();

        _service = new BookingService(
            _bookingRepositoryMock.Object,
            _cartRepositoryMock.Object);
    }

    [Test]
    public async Task GetMyBookingsAsync_ReturnsUserBookings()
    {
        var userId = Guid.NewGuid();
        var bookings = new List<Booking.Application.Models.Booking>
        {
            new Booking.Application.Models.Booking { UserId = userId, TotalAmount = 150.00m, Status = BookingStatus.CONFIRMED }
        };

        _bookingRepositoryMock
            .Setup(r => r.GetByUserIdAsync(userId))
            .ReturnsAsync(bookings);

        var result = await _service.GetMyBookingsAsync(userId);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(1));
        Assert.That(result.First().TotalAmount, Is.EqualTo(150.00m));
    }

    [Test]
    public async Task CancelBookingAsync_ValidBooking_UpdatesStatusToCancelled()
    {
        var userId = Guid.NewGuid();
        var bookingId = Guid.NewGuid();
        var booking = new Booking.Application.Models.Booking
        {
            Id = bookingId,
            UserId = userId,
            Status = BookingStatus.CONFIRMED
        };

        _bookingRepositoryMock
            .Setup(r => r.GetByIdAsync(bookingId))
            .ReturnsAsync(booking);

        var result = await _service.CancelBookingAsync(bookingId, userId);

        Assert.That(result.Status, Is.EqualTo("CANCELLED"));
        _bookingRepositoryMock.Verify(r => r.Update(It.IsAny<Booking.Application.Models.Booking>()), Times.Once);
    }

    [Test]
    public async Task GetDashboardSummaryAsync_ReturnsAggregatedMetrics()
    {
        _bookingRepositoryMock
            .Setup(r => r.CountAsync())
            .ReturnsAsync(5);

        _bookingRepositoryMock
            .Setup(r => r.GetAllAsync(1, 1000))
            .ReturnsAsync(new List<Booking.Application.Models.Booking>
            {
                new Booking.Application.Models.Booking { TotalAmount = 200m, Status = BookingStatus.CONFIRMED },
                new Booking.Application.Models.Booking { TotalAmount = 300m, Status = BookingStatus.COMPLETED },
                new Booking.Application.Models.Booking { TotalAmount = 100m, Status = BookingStatus.REFUND_REQUESTED }
            });

        var result = await _service.GetDashboardSummaryAsync();

        Assert.That(result.TotalBookings, Is.EqualTo(5));
        Assert.That(result.TotalRevenue, Is.EqualTo(500m));
        Assert.That(result.PendingRefunds, Is.EqualTo(1));
    }
}
