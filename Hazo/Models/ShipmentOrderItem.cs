namespace Hazo.Models;

public class ShipmentOrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }

    public ShipmentOrder Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
