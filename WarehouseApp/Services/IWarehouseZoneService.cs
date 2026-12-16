using WarehouseApp.Models;

namespace WarehouseApp.Services;

public interface IWarehouseZoneService
{
    List<WarehouseZone> GetAll(string? temperatureType = null);
    WarehouseZone GetById(int id);
    WarehouseZone Create(WarehouseZone zone);
    WarehouseZone Update(int id, WarehouseZone zone);
    bool Delete(int id);
}
