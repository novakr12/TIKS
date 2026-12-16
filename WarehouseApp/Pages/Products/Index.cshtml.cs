using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WarehouseApp.Models;
using WarehouseApp.Services;

namespace WarehouseApp.Pages.Products;

public class IndexModel : PageModel
{
    private readonly IProductService _productService;

    public IndexModel(IProductService productService)
    {
        _productService = productService;
    }

    public List<Product> Products { get; set; } = new();
    public Product? SelectedProduct { get; set; }
    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
        LoadProducts();
    }

    public IActionResult OnPostFilter(int? filterSupplierId)
    {
        try
        {
            Products = _productService.GetAll(filterSupplierId);
            SuccessMessage = $"Prikazano proizvoda: {Products.Count}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Products = _productService.GetAll();
        }

        return Page();
    }

    public IActionResult OnPostGetById(int searchId)
    {
        try
        {
            SelectedProduct = _productService.GetById(searchId);
            SuccessMessage = $"Pronadjen proizvod: {SelectedProduct.Name}";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadProducts();
        return Page();
    }

    public IActionResult OnPostCreate(string? name, string? sku, decimal price, int quantity, int supplierId)
    {
        try
        {
            var created = _productService.Create(new Product
            {
                Name = name ?? string.Empty,
                Sku = sku ?? string.Empty,
                Price = price,
                Quantity = quantity,
                SupplierId = supplierId
            });
            SuccessMessage = $"Uspesno kreiran proizvod #{created.Id} ({created.Name}).";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadProducts();
        return Page();
    }

    public IActionResult OnPostUpdate(int id, string? name, string? sku, decimal price, int quantity, int supplierId)
    {
        try
        {
            var updated = _productService.Update(id, new Product
            {
                Name = name ?? string.Empty,
                Sku = sku ?? string.Empty,
                Price = price,
                Quantity = quantity,
                SupplierId = supplierId
            });
            SuccessMessage = $"Uspesno izmenjen proizvod #{updated.Id} ({updated.Name}).";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadProducts();
        return Page();
    }

    public IActionResult OnPostDelete(int id)
    {
        try
        {
            _productService.Delete(id);
            SuccessMessage = $"Uspesno obrisan proizvod #{id}.";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }

        LoadProducts();
        return Page();
    }

    private void LoadProducts()
    {
        Products = _productService.GetAll();
    }
}
