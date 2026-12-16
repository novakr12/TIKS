using System.Text.Json;
using WarehouseApp.Models;

namespace WarehouseApp.Data;

public class WarehouseSnapshot
{
    public List<Supplier> Suppliers { get; set; } = new();
    public List<Product> Products { get; set; } = new();
    public int NextSupplierId { get; set; } = 1;
    public int NextProductId { get; set; } = 1;
}

public class WarehouseStore
{
    private readonly object _lock = new();
    private readonly string? _filePath;
    private WarehouseSnapshot _state = new();

    public WarehouseStore(string? filePath = null, bool seedOnInit = true)
    {
        _filePath = filePath;
        if (!string.IsNullOrWhiteSpace(_filePath) && File.Exists(_filePath))
        {
            LoadFromFile();
        }
        else if (seedOnInit)
        {
            SeedTestData();
        }
    }

    public List<Supplier> Suppliers => _state.Suppliers;
    public List<Product> Products => _state.Products;

    public int GetNextSupplierId()
    {
        lock (_lock)
        {
            return _state.NextSupplierId++;
        }
    }

    public int GetNextProductId()
    {
        lock (_lock)
        {
            return _state.NextProductId++;
        }
    }

    public void SaveChanges()
    {
        lock (_lock)
        {
            if (string.IsNullOrWhiteSpace(_filePath))
            {
                return;
            }

            var json = JsonSerializer.Serialize(_state, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }

    public void ClearAll()
    {
        lock (_lock)
        {
            _state = new WarehouseSnapshot();
            SaveChanges();
        }
    }

    public void SeedTestData()
    {
        lock (_lock)
        {
            _state = new WarehouseSnapshot
            {
                Suppliers = new List<Supplier>
                {
                    new Supplier
                    {
                        Id = 1,
                        Name = "TechDistribucija DOO",
                        Email = "office@techdist.rs",
                        Phone = "011234567",
                        City = "Beograd",
                        MaxProducts = 5
                    },
                    new Supplier
                    {
                        Id = 2,
                        Name = "BalkanLogistika",
                        Email = "info@balkanlogistika.rs",
                        Phone = "018555333",
                        City = "Nis",
                        MaxProducts = 2
                    },
                    new Supplier
                    {
                        Id = 3,
                        Name = "SeverPromet",
                        Email = "kontakt@severpromet.rs",
                        Phone = "021444888",
                        City = "Novi Sad",
                        MaxProducts = 10
                    }
                },
                Products = new List<Product>
                {
                    new Product
                    {
                        Id = 1,
                        Name = "Industrijski skener bar-kodova",
                        Sku = "SCN-100",
                        Price = 14500m,
                        Quantity = 12,
                        SupplierId = 1
                    },
                    new Product
                    {
                        Id = 2,
                        Name = "Paletni viljuskar rucni",
                        Sku = "PAL-200",
                        Price = 42000m,
                        Quantity = 0,
                        SupplierId = 1
                    },
                    new Product
                    {
                        Id = 3,
                        Name = "Zastitni slem",
                        Sku = "SLM-300",
                        Price = 1800m,
                        Quantity = 25,
                        SupplierId = 2
                    },
                    new Product
                    {
                        Id = 4,
                        Name = "Magacinska polica metalna",
                        Sku = "POL-400",
                        Price = 8900m,
                        Quantity = 0,
                        SupplierId = 2
                    }
                },
                NextSupplierId = 4,
                NextProductId = 5
            };

            SaveChanges();
        }
    }

    private void LoadFromFile()
    {
        lock (_lock)
        {
            if (string.IsNullOrWhiteSpace(_filePath) || !File.Exists(_filePath))
            {
                return;
            }

            var json = File.ReadAllText(_filePath);
            var loaded = JsonSerializer.Deserialize<WarehouseSnapshot>(json);
            if (loaded != null)
            {
                _state = loaded;
            }
        }
    }
}
