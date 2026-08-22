using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StayEasy.Catalog.Application.DTOs;
using StayEasy.Catalog.Application.Interfaces;
using StayEasy.Catalog.Application.Services;

namespace StayEasy.Catalog.API.Controllers;

[ApiController]
[Route("api/catalog")]
public class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService) => _catalogService = catalogService;

    [Authorize]
    [HttpGet("hotels")]
    public async Task<IActionResult> GetHotels(
        [FromQuery] string? city,
        [FromQuery] string? country,
        [FromQuery] int? starRating,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var result = await _catalogService.GetHotelsAsync(city, country, starRating, minPrice, maxPrice);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("hotels/{id:guid}")]
    public async Task<IActionResult> GetHotelById(Guid id)
    {
        var result = await _catalogService.GetHotelByIdAsync(id);
        return Ok(result);
    }

    [Authorize]
    [HttpGet("hotels/{id:guid}/rooms")]
    public async Task<IActionResult> GetRoomsByHotel(Guid id)
    {
        var result = await _catalogService.GetRoomsByHotelAsync(id);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpGet("featured-hotels")]
    public async Task<IActionResult> GetFeaturedHotels()
    {
        var result = await _catalogService.GetFeaturedHotelsAsync();
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpGet("destinations")]
    public async Task<IActionResult> GetDestinations()
    {
        var result = await _catalogService.GetDestinationsAsync();
        return Ok(result);
    }

    [Authorize]
    [HttpGet("rooms/{roomTypeId:guid}/availability")]
    public async Task<IActionResult> GetRoomAvailability(
        Guid roomTypeId,
        [FromQuery] DateOnly checkIn,
        [FromQuery] DateOnly checkOut,
        [FromServices] IAvailabilityRepository availabilityRepository)
    {
        var result = await availabilityRepository.GetAvailabilityAsync(roomTypeId, checkIn, checkOut);
        return Ok(result);
    }
}

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminCatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public AdminCatalogController(ICatalogService catalogService) => _catalogService = catalogService;

    [HttpPost("hotels")]
    public async Task<IActionResult> CreateHotel([FromBody] CreateHotelDto dto)
    {
        var result = await _catalogService.CreateHotelAsync(dto);
        return CreatedAtAction(nameof(CreateHotel), new { id = result.Id }, result);
    }

    [HttpPut("hotels/{id:guid}")]
    public async Task<IActionResult> UpdateHotel(Guid id, [FromBody] UpdateHotelDto dto)
    {
        var result = await _catalogService.UpdateHotelAsync(id, dto);
        return Ok(result);
    }

    [HttpDelete("hotels/{id:guid}")]
    public async Task<IActionResult> DeleteHotel(Guid id)
    {
        await _catalogService.DeleteHotelAsync(id);
        return Ok(new { message = "Hotel deactivated successfully." });
    }

    [HttpPost("hotels/{id:guid}/rooms")]
    public async Task<IActionResult> CreateRoomType(Guid id, [FromBody] CreateRoomTypeDto dto)
    {
        var result = await _catalogService.CreateRoomTypeAsync(id, dto);
        return CreatedAtAction(nameof(CreateRoomType), new { id = result.Id }, result);
    }

    [HttpPut("rooms/{id:guid}")]
    public async Task<IActionResult> UpdateRoomType(Guid id, [FromBody] UpdateRoomTypeDto dto)
    {
        var result = await _catalogService.UpdateRoomTypeAsync(id, dto);
        return Ok(result);
    }
}
