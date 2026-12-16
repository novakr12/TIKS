using WarehouseApp.Models;

namespace WarehouseApp.Services;

public interface IProductService
{
    List<Product> GetAll(int? supplierId = null);
    Product GetById(int id);
    Product Create(Product product);
    Product Update(int id, Product product);
    bool Delete(int id);
}
