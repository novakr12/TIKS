using Microsoft.AspNetCore.Mvc;
using WarehouseApp.Data;

namespace WarehouseApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeedController : ControllerBase
{
    private readonly WarehouseStore _store;

    public SeedController(WarehouseStore store)
    {
        _store = store;
    }

    [HttpPost]
    public IActionResult ResetTestData()
    {
        _store.SeedTestData();
        return Ok(new
        {
            message = "Test podaci su uspesno ucitani.",
            suppliersCount = _store.Suppliers.Count,
            productsCount = _store.Products.Count,
            warehouseZonesCount = _store.WarehouseZones.Count,
            stockShipmentsCount = _store.StockShipments.Count
        });
    }
}
