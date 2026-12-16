using WarehouseApp.Models;

namespace WarehouseApp.Services;

public interface ISupplierService
{
    List<Supplier> GetAll(string? city = null);
    Supplier GetById(int id);
    Supplier Create(Supplier supplier);
    Supplier Update(int id, Supplier supplier);
    bool Delete(int id);
}
