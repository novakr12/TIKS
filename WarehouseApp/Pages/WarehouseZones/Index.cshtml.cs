using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WarehouseApp.Models;
using WarehouseApp.Services;

namespace WarehouseApp.Pages.WarehouseZones;

public class IndexModel : PageModel
{
    private readonly IWarehouseZoneService _zoneService;

    public IndexModel(IWarehouseZoneService zoneService)
    {
        _zoneService = zoneService;
    }

    public List<WarehouseZone> Zones { get; set; } = new();
    public WarehouseZone? SelectedZone { get; set; }
    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FilterTemperatureType { get; set; }

    public void OnGet()
    {
        LoadZones(FilterTemperatureType);
    }

    public IActionResult OnPostFilter(string? filterTemperatureType)
    {
        FilterTemperatureType = filterTemperatureType;
        try
        {
            Zones = _zoneService.GetAll(filterTemperatureType);
            SuccessMessage = $"Prikazano zona: {Zones.Count}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Zones = _zoneService.GetAll();
        }

        return Page();
    }

    public IActionResult OnPostGetById(int searchId)
    {
        try
        {
            SelectedZone = _zoneService.GetById(searchId);
            SuccessMessage = $"Pronadjena zona: {SelectedZone.Name}";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadZones();
        return Page();
    }

    public IActionResult OnPostCreate(string? code, string? name, string? temperatureType, int maxCapacity, int currentOccupancy)
    {
        try
        {
            var created = _zoneService.Create(new WarehouseZone
            {
                Code = code ?? string.Empty,
                Name = name ?? string.Empty,
                TemperatureType = temperatureType ?? string.Empty,
                MaxCapacity = maxCapacity,
                CurrentOccupancy = currentOccupancy
            });
            SuccessMessage = $"Uspesno kreirana zona #{created.Id} ({created.Code}).";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadZones();
        return Page();
    }

    public IActionResult OnPostUpdate(int id, string? code, string? name, string? temperatureType, int maxCapacity)
    {
        try
        {
            var updated = _zoneService.Update(id, new WarehouseZone
            {
                Code = code ?? string.Empty,
                Name = name ?? string.Empty,
                TemperatureType = temperatureType ?? string.Empty,
                MaxCapacity = maxCapacity
            });
            SuccessMessage = $"Uspesno izmenjena zona #{updated.Id} ({updated.Code}).";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadZones();
        return Page();
    }

    public IActionResult OnPostDelete(int id)
    {
        try
        {
            _zoneService.Delete(id);
            SuccessMessage = $"Uspesno obrisana zona #{id}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadZones();
        return Page();
    }

    private void LoadZones(string? temperatureType = null)
    {
        try
        {
            Zones = _zoneService.GetAll(temperatureType);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Zones = _zoneService.GetAll();
        }
    }
}
