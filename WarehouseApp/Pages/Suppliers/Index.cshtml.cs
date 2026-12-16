using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WarehouseApp.Models;
using WarehouseApp.Services;

namespace WarehouseApp.Pages.Suppliers;

public class IndexModel : PageModel
{
    private readonly ISupplierService _supplierService;

    public IndexModel(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    public List<Supplier> Suppliers { get; set; } = new();
    public Supplier? SelectedSupplier { get; set; }
    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? FilterCity { get; set; }

    public void OnGet()
    {
        LoadSuppliers(FilterCity);
    }

    public IActionResult OnPostFilter(string? filterCity)
    {
        FilterCity = filterCity;
        try
        {
            Suppliers = _supplierService.GetAll(filterCity);
            SuccessMessage = $"Prikazano dobavljaca: {Suppliers.Count}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Suppliers = _supplierService.GetAll();
        }

        return Page();
    }

    public IActionResult OnPostGetById(int searchId)
    {
        try
        {
            SelectedSupplier = _supplierService.GetById(searchId);
            SuccessMessage = $"Pronadjen dobavljac: {SelectedSupplier.Name}";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadSuppliers();
        return Page();
    }

    public IActionResult OnPostCreate(string? name, string? email, string? phone, string? city, int maxProducts)
    {
        try
        {
            var created = _supplierService.Create(new Supplier
            {
                Name = name ?? string.Empty,
                Email = email ?? string.Empty,
                Phone = phone ?? string.Empty,
                City = city ?? string.Empty,
                MaxProducts = maxProducts
            });
            SuccessMessage = $"Uspesno kreiran dobavljac #{created.Id} ({created.Name}).";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadSuppliers();
        return Page();
    }

    public IActionResult OnPostUpdate(int id, string? name, string? email, string? phone, string? city, int maxProducts)
    {
        try
        {
            var updated = _supplierService.Update(id, new Supplier
            {
                Name = name ?? string.Empty,
                Email = email ?? string.Empty,
                Phone = phone ?? string.Empty,
                City = city ?? string.Empty,
                MaxProducts = maxProducts
            });
            SuccessMessage = $"Uspesno izmenjen dobavljac #{updated.Id} ({updated.Name}).";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadSuppliers();
        return Page();
    }

    public IActionResult OnPostDelete(int id)
    {
        try
        {
            _supplierService.Delete(id);
            SuccessMessage = $"Uspesno obrisan dobavljac #{id}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadSuppliers();
        return Page();
    }

    private void LoadSuppliers(string? city = null)
    {
        try
        {
            Suppliers = _supplierService.GetAll(city);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Suppliers = _supplierService.GetAll();
        }
    }
}
