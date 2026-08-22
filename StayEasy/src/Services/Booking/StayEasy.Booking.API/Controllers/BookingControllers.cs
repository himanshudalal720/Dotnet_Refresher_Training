using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayEasy.Booking.Application.DTOs;
using StayEasy.Booking.Application.Services;

namespace StayEasy.Booking.API.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly ICartService _cartService;
    private readonly IItineraryService _itineraryService;

    public BookingsController(
        IBookingService bookingService,
        ICartService cartService,
        IItineraryService itineraryService)
    {
        _bookingService = bookingService;
        _cartService = cartService;
        _itineraryService = itineraryService;
    }

    // ── Cart ──────────────────────────────────────────────────────────────

    [HttpGet("cart")]
    public async Task<IActionResult> GetCart()
    {
        var result = await _cartService.GetCartAsync(GetUserId());
        return Ok(result);
    }

    [HttpPost("cart/add")]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
    {
        var result = await _cartService.AddToCartAsync(GetUserId(), dto);
        return Ok(result);
    }

    [HttpDelete("cart/{itemId:guid}")]
    public async Task<IActionResult> RemoveFromCart(Guid itemId)
    {
        var result = await _cartService.RemoveFromCartAsync(GetUserId(), itemId);
        return Ok(result);
    }

    // ── Checkout & Payment ────────────────────────────────────────────────

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] CheckoutDto dto)
    {
        var result = await _bookingService.CheckoutAsync(GetUserId(), dto);
        return Ok(result);
    }

    [HttpPost("payment/simulate")]
    public async Task<IActionResult> SimulatePayment([FromBody] SimulatePaymentDto dto)
    {
        var result = await _bookingService.SimulatePaymentAsync(GetUserId(), dto);
        return Ok(result);
    }

    // ── Bookings ──────────────────────────────────────────────────────────

    [HttpGet("my-bookings")]
    public async Task<IActionResult> GetMyBookings()
    {
        var result = await _bookingService.GetMyBookingsAsync(GetUserId());
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetBookingById(Guid id)
    {
        var isAdmin = User.IsInRole("Admin");
        var result = await _bookingService.GetBookingByIdAsync(id, GetUserId(), isAdmin);
        return Ok(result);
    }

    [HttpDelete("{id:guid}/cancel")]
    public async Task<IActionResult> CancelBooking(Guid id)
    {
        var result = await _bookingService.CancelBookingAsync(id, GetUserId());
        return Ok(result);
    }

    [HttpPost("{id:guid}/refund-request")]
    public async Task<IActionResult> RequestRefund(Guid id)
    {
        var result = await _bookingService.RequestRefundAsync(id, GetUserId());
        return Ok(result);
    }

    // ── Itinerary ─────────────────────────────────────────────────────────

    [HttpPost("itinerary")]
    public async Task<IActionResult> CreateItinerary([FromBody] CreateItineraryDto dto)
    {
        var result = await _itineraryService.CreateItineraryAsync(GetUserId(), dto);
        return CreatedAtAction(nameof(CreateItinerary), new { id = result.Id }, result);
    }

    [HttpGet("itinerary")]
    public async Task<IActionResult> GetItineraries()
    {
        var result = await _itineraryService.GetItinerariesAsync(GetUserId());
        return Ok(result);
    }

    [HttpPut("itinerary/{id:guid}")]
    public async Task<IActionResult> UpdateItinerary(Guid id, [FromBody] UpdateItineraryDto dto)
    {
        var result = await _itineraryService.UpdateItineraryAsync(id, GetUserId(), dto);
        return Ok(result);
    }

    [HttpDelete("itinerary/{id:guid}")]
    public async Task<IActionResult> DeleteItinerary(Guid id)
    {
        await _itineraryService.DeleteItineraryAsync(id, GetUserId());
        return Ok(new { message = "Itinerary deleted." });
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirstValue("userId")
            ?? throw new UnauthorizedAccessException("userId claim is missing.");
        return Guid.Parse(claim);
    }
}

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminBookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public AdminBookingsController(IBookingService bookingService) => _bookingService = bookingService;

    [HttpGet("bookings")]
    public async Task<IActionResult> GetAllBookings([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _bookingService.GetAllBookingsAsync(page, pageSize);
        return Ok(result);
    }

    [HttpGet("bookings/recent")]
    public async Task<IActionResult> GetRecentBookings()
    {
        var result = await _bookingService.GetRecentBookingsAsync();
        return Ok(result);
    }

    [HttpPut("bookings/{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateBookingStatusRequest request)
    {
        var result = await _bookingService.UpdateBookingStatusAsync(id, request.Status, request.Reason);
        return Ok(result);
    }

    [HttpPost("bookings/{id:guid}/approve-refund")]
    public async Task<IActionResult> ApproveRefund(Guid id)
    {
        var result = await _bookingService.ApproveRefundAsync(id);
        return Ok(result);
    }

    [HttpGet("dashboard/summary")]
    public async Task<IActionResult> GetDashboardSummary()
    {
        var result = await _bookingService.GetDashboardSummaryAsync();
        return Ok(result);
    }

    [HttpGet("reports/occupancy")]
    public async Task<IActionResult> GetOccupancyReport([FromQuery] DateTime start, [FromQuery] DateTime end)
    {
        var result = await _bookingService.GetOccupancyReportAsync(start, end);
        return Ok(result);
    }

    [HttpGet("reports/revenue")]
    public async Task<IActionResult> GetRevenueReport([FromQuery] DateTime start, [FromQuery] DateTime end)
    {
        var result = await _bookingService.GetRevenueReportAsync(start, end);
        return Ok(result);
    }

    [HttpGet("reports/cancellations")]
    public async Task<IActionResult> GetCancellationReport([FromQuery] DateTime start, [FromQuery] DateTime end)
    {
        var result = await _bookingService.GetCancellationReportAsync(start, end);
        return Ok(result);
    }
}

public record UpdateBookingStatusRequest(int Status, string? Reason = null);
