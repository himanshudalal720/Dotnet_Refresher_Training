namespace StayEasy.Shared.Contracts;

public class RoomAvailabilityDto
{
    public Guid RoomTypeId { get; set; }
    public DateOnly Date { get; set; }
    public int AvailableCount { get; set; }
}
