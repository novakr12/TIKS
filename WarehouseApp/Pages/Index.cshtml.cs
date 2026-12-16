using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WarehouseApp.Data;

namespace WarehouseApp.Pages;

public class IndexModel : PageModel
{
    private readonly WarehouseStore _store;

    public IndexModel(WarehouseStore store)
    {
        _store = store;
    }

    public int SuppliersCount { get; set; }
    public int ProductsCount { get; set; }
    public int ZonesCount { get; set; }
    public int ShipmentsCount { get; set; }
    public string? StatusMessage { get; set; }

    public void OnGet()
    {
        LoadCounts();
    }

    public IActionResult OnPostSeed()
    {
        _store.SeedTestData();
        StatusMessage = "Test podaci su uspesno resetovani.";
        LoadCounts();
        return Page();
    }

    private void LoadCounts()
    {
        SuppliersCount = _store.Suppliers.Count;
        ProductsCount = _store.Products.Count;
        ZonesCount = _store.WarehouseZones.Count;
        ShipmentsCount = _store.StockShipments.Count;
    }
}
