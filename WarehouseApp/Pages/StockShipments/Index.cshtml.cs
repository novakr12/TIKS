using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WarehouseApp.Models;
using WarehouseApp.Services;

namespace WarehouseApp.Pages.StockShipments;

public class IndexModel : PageModel
{
    private readonly IStockShipmentService _shipmentService;

    public IndexModel(IStockShipmentService shipmentService)
    {
        _shipmentService = shipmentService;
    }

    public List<StockShipment> Shipments { get; set; } = new();
    public StockShipment? SelectedShipment { get; set; }
    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FilterType { get; set; }

    public void OnGet()
    {
        LoadShipments(FilterType);
    }

    public IActionResult OnPostFilter(string? filterType)
    {
        FilterType = filterType;
        try
        {
            Shipments = _shipmentService.GetAll(filterType);
            SuccessMessage = $"Prikazano posiljki: {Shipments.Count}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Shipments = _shipmentService.GetAll();
        }

        return Page();
    }

    public IActionResult OnPostGetById(int searchId)
    {
        try
        {
            SelectedShipment = _shipmentService.GetById(searchId);
            SuccessMessage = $"Pronadjena posiljka: {SelectedShipment.ReferenceCode}";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadShipments();
        return Page();
    }

    public IActionResult OnPostCreate(string? referenceCode, int productId, int warehouseZoneId, string? type, int quantity, string? status)
    {
        try
        {
            var created = _shipmentService.Create(new StockShipment
            {
                ReferenceCode = referenceCode ?? string.Empty,
                ProductId = productId,
                WarehouseZoneId = warehouseZoneId,
                Type = type ?? string.Empty,
                Quantity = quantity,
                Status = status ?? string.Empty
            });
            SuccessMessage = $"Uspesno kreirana posiljka #{created.Id} ({created.ReferenceCode}).";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadShipments();
        return Page();
    }

    public IActionResult OnPostUpdate(int id, string? referenceCode, int productId, int warehouseZoneId, string? type, int quantity, string? status)
    {
        try
        {
            var updated = _shipmentService.Update(id, new StockShipment
            {
                ReferenceCode = referenceCode ?? string.Empty,
                ProductId = productId,
                WarehouseZoneId = warehouseZoneId,
                Type = type ?? string.Empty,
                Quantity = quantity,
                Status = status ?? string.Empty
            });
            SuccessMessage = $"Uspesno izmenjena posiljka #{updated.Id} ({updated.ReferenceCode}).";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadShipments();
        return Page();
    }

    public IActionResult OnPostDelete(int id)
    {
        try
        {
            _shipmentService.Delete(id);
            SuccessMessage = $"Uspesno obrisana posiljka #{id}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadShipments();
        return Page();
    }

    private void LoadShipments(string? type = null)
    {
        try
        {
            Shipments = _shipmentService.GetAll(type);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Shipments = _shipmentService.GetAll();
        }
    }
}
