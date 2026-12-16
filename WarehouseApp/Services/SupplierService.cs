using WarehouseApp.Data;
using WarehouseApp.Models;

namespace WarehouseApp.Services;

public class SupplierService : ISupplierService
{
    private readonly WarehouseStore _store;

    public SupplierService(WarehouseStore store)
    {
        _store = store;
    }

    public List<Supplier> GetAll(string? city = null)
    {
        if (city != null)
        {
            if (city.Length > 50)
            {
                throw new ArgumentException("Naziv grada ne sme biti duzi od 50 karaktera.");
            }

            if (city.Any(char.IsDigit))
            {
                throw new InvalidOperationException("Naziv grada ne sme sadrzati brojeve.");
            }

            var trimmed = city.Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                return _store.Suppliers
                    .Where(s => s.City.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(s => s.Id)
                    .ToList();
            }
        }

        return _store.Suppliers.OrderBy(s => s.Id).ToList();
    }

    public Supplier GetById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID dobavljaca mora biti pozitivan broj.");
        }

        var supplier = _store.Suppliers.FirstOrDefault(s => s.Id == id);
        if (supplier == null)
        {
            throw new KeyNotFoundException($"Dobavljac sa ID-jem {id} ne postoji.");
        }

        return supplier;
    }

    public Supplier Create(Supplier supplier)
    {
        ValidateSupplier(supplier);

        if (_store.Suppliers.Any(s => s.Email.Equals(supplier.Email.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Dobavljac sa unetim emailom vec postoji.");
        }

        if (_store.Suppliers.Any(s => s.Name.Equals(supplier.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Dobavljac sa unetim nazivom vec postoji.");
        }

        var created = new Supplier
        {
            Id = _store.GetNextSupplierId(),
            Name = supplier.Name.Trim(),
            Email = supplier.Email.Trim(),
            Phone = supplier.Phone.Trim(),
            City = supplier.City.Trim(),
            MaxProducts = supplier.MaxProducts
        };

        _store.Suppliers.Add(created);
        _store.SaveChanges();
        return created;
    }

    public Supplier Update(int id, Supplier supplier)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID dobavljaca mora biti pozitivan broj.");
        }

        ValidateSupplier(supplier);

        var existing = _store.Suppliers.FirstOrDefault(s => s.Id == id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Dobavljac sa ID-jem {id} ne postoji.");
        }

        if (_store.Suppliers.Any(s => s.Id != id && s.Email.Equals(supplier.Email.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Drugi dobavljac sa unetim emailom vec postoji.");
        }

        if (_store.Suppliers.Any(s => s.Id != id && s.Name.Equals(supplier.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Drugi dobavljac sa unetim nazivom vec postoji.");
        }

        var currentProductCount = _store.Products.Count(p => p.SupplierId == id);
        if (supplier.MaxProducts < currentProductCount)
        {
            throw new InvalidOperationException("Maksimalan broj proizvoda ne moze biti manji od trenutnog broja proizvoda dobavljaca.");
        }

        existing.Name = supplier.Name.Trim();
        existing.Email = supplier.Email.Trim();
        existing.Phone = supplier.Phone.Trim();
        existing.City = supplier.City.Trim();
        existing.MaxProducts = supplier.MaxProducts;

        _store.SaveChanges();
        return existing;
    }

    public bool Delete(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID dobavljaca mora biti pozitivan broj.");
        }

        var existing = _store.Suppliers.FirstOrDefault(s => s.Id == id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Dobavljac sa ID-jem {id} ne postoji.");
        }

        if (_store.Products.Any(p => p.SupplierId == id))
        {
            throw new InvalidOperationException("Nije moguce obrisati dobavljaca koji ima vezane proizvode.");
        }

        _store.Suppliers.Remove(existing);
        _store.SaveChanges();
        return true;
    }

    private static void ValidateSupplier(Supplier? supplier)
    {
        if (supplier == null)
        {
            throw new ArgumentNullException(nameof(supplier), "Podaci o dobavljacu su obavezni.");
        }

        if (string.IsNullOrWhiteSpace(supplier.Name) || supplier.Name.Trim().Length < 2 || supplier.Name.Trim().Length > 100)
        {
            throw new ArgumentException("Naziv dobavljaca mora imati izmedju 2 i 100 karaktera.");
        }

        if (string.IsNullOrWhiteSpace(supplier.Email) || !supplier.Email.Contains('@') || !supplier.Email.Contains('.'))
        {
            throw new ArgumentException("Email adresa dobavljaca nije u validnom formatu.");
        }

        if (string.IsNullOrWhiteSpace(supplier.Phone) || supplier.Phone.Trim().Length < 6 || supplier.Phone.Trim().Length > 20)
        {
            throw new ArgumentException("Broj telefona mora imati izmedju 6 i 20 karaktera.");
        }

        if (string.IsNullOrWhiteSpace(supplier.City) || supplier.City.Trim().Length < 2 || supplier.City.Trim().Length > 50)
        {
            throw new ArgumentException("Grad mora imati izmedju 2 i 50 karaktera.");
        }

        if (supplier.MaxProducts <= 0 || supplier.MaxProducts > 10000)
        {
            throw new ArgumentException("Maksimalan broj proizvoda mora biti izmedju 1 i 10000.");
        }
    }
}
