using System.Text.Json;
using WarehouseApp.Models;

namespace WarehouseApp.Data;

public class WarehouseSnapshot
{
    public List<Supplier> Suppliers { get; set; } = new();
    public List<Product> Products { get; set; } = new();
    public List<WarehouseZone> WarehouseZones { get; set; } = new();
    public List<StockShipment> StockShipments { get; set; } = new();
    public int NextSupplierId { get; set; } = 1;
    public int NextProductId { get; set; } = 1;
    public int NextWarehouseZoneId { get; set; } = 1;
    public int NextStockShipmentId { get; set; } = 1;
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
    public List<WarehouseZone> WarehouseZones => _state.WarehouseZones;
    public List<StockShipment> StockShipments => _state.StockShipments;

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

    public int GetNextWarehouseZoneId()
    {
        lock (_lock)
        {
            return _state.NextWarehouseZoneId++;
        }
    }

    public int GetNextStockShipmentId()
    {
        lock (_lock)
        {
            return _state.NextStockShipmentId++;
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
                WarehouseZones = new List<WarehouseZone>
                {
                    new WarehouseZone
                    {
                        Id = 1,
                        Code = "Z-A1",
                        Name = "Zona A - Elektronika",
                        TemperatureType = "Ambient",
                        MaxCapacity = 50,
                        CurrentOccupancy = 12
                    },
                    new WarehouseZone
                    {
                        Id = 2,
                        Code = "Z-B1",
                        Name = "Zona B - Hladnjaca",
                        TemperatureType = "Cold",
                        MaxCapacity = 30,
                        CurrentOccupancy = 25
                    },
                    new WarehouseZone
                    {
                        Id = 3,
                        Code = "Z-C1",
                        Name = "Zona C - Rezerva",
                        TemperatureType = "Frozen",
                        MaxCapacity = 40,
                        CurrentOccupancy = 0
                    }
                },
                StockShipments = new List<StockShipment>
                {
                    new StockShipment
                    {
                        Id = 1,
                        ReferenceCode = "SHP-001",
                        ProductId = 1,
                        WarehouseZoneId = 1,
                        Type = "IN",
                        Quantity = 12,
                        Status = "Completed"
                    },
                    new StockShipment
                    {
                        Id = 2,
                        ReferenceCode = "SHP-002",
                        ProductId = 3,
                        WarehouseZoneId = 2,
                        Type = "IN",
                        Quantity = 25,
                        Status = "Completed"
                    },
                    new StockShipment
                    {
                        Id = 3,
                        ReferenceCode = "SHP-003",
                        ProductId = 1,
                        WarehouseZoneId = 1,
                        Type = "IN",
                        Quantity = 5,
                        Status = "Pending"
                    }
                },
                NextSupplierId = 4,
                NextProductId = 5,
                NextWarehouseZoneId = 4,
                NextStockShipmentId = 4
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
