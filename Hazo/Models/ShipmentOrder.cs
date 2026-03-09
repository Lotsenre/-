namespace Hazo.Models;

public class ShipmentOrder
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int ContractorId { get; set; }
    public int WarehouseId { get; set; }
    public string Status { get; set; } = "new";
    public int CreatedBy { get; set; }
    public decimal TotalWeightKg { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Contractor Contractor { get; set; } = null!;
    public Warehouse Warehouse { get; set; } = null!;
    public User Creator { get; set; } = null!;
    public ICollection<ShipmentOrderItem> Items { get; set; } = new List<ShipmentOrderItem>();
    public ICollection<DeliveryRoute> Routes { get; set; } = new List<DeliveryRoute>();
}
