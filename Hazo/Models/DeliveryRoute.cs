namespace Hazo.Models;

public class DeliveryRoute
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int VehicleId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public DateTime DepartureDate { get; set; }
    public DateTime? ArrivalDate { get; set; }
    public decimal? DistanceKm { get; set; }
    public string Status { get; set; } = "planned";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ShipmentOrder Order { get; set; } = null!;
    public Vehicle Vehicle { get; set; } = null!;
}
