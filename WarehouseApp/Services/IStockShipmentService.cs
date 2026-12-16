using WarehouseApp.Models;

namespace WarehouseApp.Services;

public interface IStockShipmentService
{
    List<StockShipment> GetAll(string? type = null);
    StockShipment GetById(int id);
    StockShipment Create(StockShipment shipment);
    StockShipment Update(int id, StockShipment shipment);
    bool Delete(int id);
}
