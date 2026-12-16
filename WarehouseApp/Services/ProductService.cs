using WarehouseApp.Data;
using WarehouseApp.Models;

namespace WarehouseApp.Services;

public class ProductService : IProductService
{
    private readonly WarehouseStore _store;

    public ProductService(WarehouseStore store)
    {
        _store = store;
    }

    public List<Product> GetAll(int? supplierId = null)
    {
        if (supplierId.HasValue)
        {
            if (supplierId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(supplierId), "ID dobavljaca mora biti pozitivan broj.");
            }

            if (!_store.Suppliers.Any(s => s.Id == supplierId.Value))
            {
                throw new KeyNotFoundException($"Dobavljac sa ID-jem {supplierId.Value} ne postoji.");
            }

            return _store.Products
                .Where(p => p.SupplierId == supplierId.Value)
                .OrderBy(p => p.Id)
                .ToList();
        }

        return _store.Products.OrderBy(p => p.Id).ToList();
    }

    public Product GetById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID proizvoda mora biti pozitivan broj.");
        }

        var product = _store.Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            throw new KeyNotFoundException($"Proizvod sa ID-jem {id} ne postoji.");
        }

        return product;
    }

    public Product Create(Product product)
    {
        ValidateProduct(product);

        var supplier = _store.Suppliers.FirstOrDefault(s => s.Id == product.SupplierId);
        if (supplier == null)
        {
            throw new KeyNotFoundException($"Dobavljac sa ID-jem {product.SupplierId} ne postoji.");
        }

        if (_store.Products.Any(p => p.Sku.Equals(product.Sku.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Proizvod sa unetim SKU kodom vec postoji.");
        }

        var supplierProductsCount = _store.Products.Count(p => p.SupplierId == product.SupplierId);
        if (supplierProductsCount >= supplier.MaxProducts)
        {
            throw new InvalidOperationException("Dobavljac je dostigao maksimalan dozvoljeni broj proizvoda.");
        }

        var created = new Product
        {
            Id = _store.GetNextProductId(),
            Name = product.Name.Trim(),
            Sku = product.Sku.Trim().ToUpperInvariant(),
            Price = product.Price,
            Quantity = product.Quantity,
            SupplierId = product.SupplierId
        };

        _store.Products.Add(created);
        _store.SaveChanges();
        return created;
    }

    public Product Update(int id, Product product)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID proizvoda mora biti pozitivan broj.");
        }

        ValidateProduct(product);

        var existing = _store.Products.FirstOrDefault(p => p.Id == id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Proizvod sa ID-jem {id} ne postoji.");
        }

        var supplier = _store.Suppliers.FirstOrDefault(s => s.Id == product.SupplierId);
        if (supplier == null)
        {
            throw new KeyNotFoundException($"Dobavljac sa ID-jem {product.SupplierId} ne postoji.");
        }

        if (_store.Products.Any(p => p.Id != id && p.Sku.Equals(product.Sku.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Drugi proizvod sa unetim SKU kodom vec postoji.");
        }

        if (existing.SupplierId != product.SupplierId)
        {
            var targetSupplierProductsCount = _store.Products.Count(p => p.SupplierId == product.SupplierId);
            if (targetSupplierProductsCount >= supplier.MaxProducts)
            {
                throw new InvalidOperationException("Ciljni dobavljac je dostigao maksimalan dozvoljeni broj proizvoda.");
            }
        }

        existing.Name = product.Name.Trim();
        existing.Sku = product.Sku.Trim().ToUpperInvariant();
        existing.Price = product.Price;
        existing.Quantity = product.Quantity;
        existing.SupplierId = product.SupplierId;

        _store.SaveChanges();
        return existing;
    }

    public bool Delete(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID proizvoda mora biti pozitivan broj.");
        }

        var existing = _store.Products.FirstOrDefault(p => p.Id == id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Proizvod sa ID-jem {id} ne postoji.");
        }

        if (existing.Quantity > 0)
        {
            throw new InvalidOperationException("Nije moguce obrisati proizvod dok je kolicina na stanju veca od 0.");
        }

        if (_store.StockShipments.Any(s => s.ProductId == id))
        {
            throw new InvalidOperationException("Nije moguce obrisati proizvod koji ima evidentirane posiljke.");
        }

        _store.Products.Remove(existing);
        _store.SaveChanges();
        return true;
    }

    private static void ValidateProduct(Product? product)
    {
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product), "Podaci o proizvodu su obavezni.");
        }

        if (string.IsNullOrWhiteSpace(product.Name) || product.Name.Trim().Length < 2 || product.Name.Trim().Length > 100)
        {
            throw new ArgumentException("Naziv proizvoda mora imati izmedju 2 i 100 karaktera.");
        }

        if (string.IsNullOrWhiteSpace(product.Sku) || product.Sku.Trim().Length < 3 || product.Sku.Trim().Length > 20)
        {
            throw new ArgumentException("SKU kod mora imati izmedju 3 i 20 karaktera.");
        }

        if (product.Price <= 0 || product.Price > 10000000m)
        {
            throw new ArgumentException("Cena proizvoda mora biti veca od 0 i manja od 10000000.");
        }

        if (product.Quantity < 0 || product.Quantity > 100000)
        {
            throw new ArgumentException("Kolicina na stanju mora biti izmedju 0 i 100000.");
        }

        if (product.SupplierId <= 0)
        {
            throw new ArgumentException("ID dobavljaca mora biti pozitivan broj.");
        }
    }
}
