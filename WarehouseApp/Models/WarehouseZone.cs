namespace WarehouseApp.Models;

public class WarehouseZone
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string TemperatureType { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
    public int CurrentOccupancy { get; set; }
}
