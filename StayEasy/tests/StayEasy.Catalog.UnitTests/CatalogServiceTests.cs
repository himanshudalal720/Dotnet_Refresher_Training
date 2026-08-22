using Moq;
using StayEasy.Catalog.Application.DTOs;
using StayEasy.Catalog.Application.Interfaces;
using StayEasy.Catalog.Application.Models;
using StayEasy.Catalog.Application.Services;

namespace StayEasy.Catalog.UnitTests;

[TestFixture]
public class CatalogServiceTests
{
    private Mock<IHotelRepository> _hotelRepositoryMock = null!;
    private Mock<IRoomTypeRepository> _roomTypeRepositoryMock = null!;
    private Mock<IDestinationRepository> _destinationRepositoryMock = null!;
    private CatalogService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _hotelRepositoryMock = new Mock<IHotelRepository>();
        _roomTypeRepositoryMock = new Mock<IRoomTypeRepository>();
        _destinationRepositoryMock = new Mock<IDestinationRepository>();

        _service = new CatalogService(
            _hotelRepositoryMock.Object,
            _roomTypeRepositoryMock.Object,
            _destinationRepositoryMock.Object);
    }

    [Test]
    public async Task GetHotelsAsync_ReturnsListOfHotels()
    {
        var hotels = new List<Hotel>
        {
            new Hotel { Name = "Grand Hotel", City = "New York", Country = "USA", StarRating = 5 }
        };

        _hotelRepositoryMock
            .Setup(r => r.GetAllAsync(null, null, null, null, null))
            .ReturnsAsync(hotels);

        var result = await _service.GetHotelsAsync(null, null, null, null, null);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count(), Is.EqualTo(1));
        Assert.That(result.First().Name, Is.EqualTo("Grand Hotel"));
    }

    [Test]
    public async Task GetHotelByIdAsync_HotelNotFound_ThrowsKeyNotFoundException()
    {
        var hotelId = Guid.NewGuid();
        _hotelRepositoryMock.Setup(r => r.GetByIdAsync(hotelId)).ReturnsAsync((Hotel?)null);

        Assert.ThrowsAsync<KeyNotFoundException>(
            () => _service.GetHotelByIdAsync(hotelId));
    }

    [Test]
    public async Task CreateHotelAsync_ValidDto_ReturnsCreatedHotelDto()
    {
        var dto = new CreateHotelDto
        {
            Name = "Beach Resort",
            Description = "Luxury resort",
            City = "Miami",
            Country = "USA",
            Address = "123 Beach Blvd",
            StarRating = 5
        };

        _hotelRepositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Hotel>()))
            .Returns(Task.CompletedTask);

        var result = await _service.CreateHotelAsync(dto);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("Beach Resort"));
        _hotelRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Hotel>()), Times.Once);
    }
}
