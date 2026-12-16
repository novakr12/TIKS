namespace WarehouseApp.Models;

public class StockShipment
{
    public int Id { get; set; }
    public string ReferenceCode { get; set; } = string.Empty;
    public int ProductId { get; set; }
    public int WarehouseZoneId { get; set; }
    public string Type { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Status { get; set; } = string.Empty;
}
