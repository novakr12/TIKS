using WarehouseApp.Data;
using WarehouseApp.Models;

namespace WarehouseApp.Services;

public class StockShipmentService : IStockShipmentService
{
    private static readonly string[] AllowedTypes = { "IN", "OUT" };
    private static readonly string[] AllowedStatuses = { "Pending", "Completed" };
    private readonly WarehouseStore _store;

    public StockShipmentService(WarehouseStore store)
    {
        _store = store;
    }

    public List<StockShipment> GetAll(string? type = null)
    {
        if (type != null)
        {
            if (type.Length > 20)
            {
                throw new ArgumentException("Tip posiljke ne sme biti duzi od 20 karaktera.");
            }

            var trimmed = type.Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                var normalizedType = AllowedTypes.FirstOrDefault(t => t.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
                if (normalizedType == null)
                {
                    throw new InvalidOperationException("Tip posiljke mora biti IN ili OUT.");
                }

                return _store.StockShipments
                    .Where(s => s.Type.Equals(normalizedType, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(s => s.Id)
                    .ToList();
            }
        }

        return _store.StockShipments.OrderBy(s => s.Id).ToList();
    }

    public StockShipment GetById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID posiljke mora biti pozitivan broj.");
        }

        var shipment = _store.StockShipments.FirstOrDefault(s => s.Id == id);
        if (shipment == null)
        {
            throw new KeyNotFoundException($"Posiljka sa ID-jem {id} ne postoji.");
        }

        return shipment;
    }

    public StockShipment Create(StockShipment shipment)
    {
        var (normalizedType, normalizedStatus) = ValidateShipment(shipment);

        var product = _store.Products.FirstOrDefault(p => p.Id == shipment.ProductId);
        if (product == null)
        {
            throw new KeyNotFoundException($"Proizvod sa ID-jem {shipment.ProductId} ne postoji.");
        }

        var zone = _store.WarehouseZones.FirstOrDefault(z => z.Id == shipment.WarehouseZoneId);
        if (zone == null)
        {
            throw new KeyNotFoundException($"Magacinska zona sa ID-jem {shipment.WarehouseZoneId} ne postoji.");
        }

        if (_store.StockShipments.Any(s => s.ReferenceCode.Equals(shipment.ReferenceCode.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Posiljka sa unetom referencom vec postoji.");
        }

        if (normalizedType == "IN")
        {
            if (zone.CurrentOccupancy + shipment.Quantity > zone.MaxCapacity)
            {
                throw new InvalidOperationException("Prijem robe bi prekoracio maksimalni kapacitet magacinske zone.");
            }

            product.Quantity += shipment.Quantity;
            zone.CurrentOccupancy += shipment.Quantity;
        }
        else
        {
            if (shipment.Quantity > product.Quantity)
            {
                throw new InvalidOperationException("Nema dovoljno kolicine proizvoda na stanju za otpremu.");
            }

            if (shipment.Quantity > zone.CurrentOccupancy)
            {
                throw new InvalidOperationException("Nema dovoljno robe u magacinskoj zoni za otpremu.");
            }

            product.Quantity -= shipment.Quantity;
            zone.CurrentOccupancy -= shipment.Quantity;
        }

        var created = new StockShipment
        {
            Id = _store.GetNextStockShipmentId(),
            ReferenceCode = shipment.ReferenceCode.Trim().ToUpperInvariant(),
            ProductId = shipment.ProductId,
            WarehouseZoneId = shipment.WarehouseZoneId,
            Type = normalizedType,
            Quantity = shipment.Quantity,
            Status = normalizedStatus
        };

        _store.StockShipments.Add(created);
        _store.SaveChanges();
        return created;
    }

    public StockShipment Update(int id, StockShipment shipment)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID posiljke mora biti pozitivan broj.");
        }

        var (normalizedType, normalizedStatus) = ValidateShipment(shipment);

        var existing = _store.StockShipments.FirstOrDefault(s => s.Id == id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Posiljka sa ID-jem {id} ne postoji.");
        }

        if (existing.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Nije moguce izmeniti posiljku koja je vec zavrsena (Completed).");
        }

        var newProduct = _store.Products.FirstOrDefault(p => p.Id == shipment.ProductId);
        if (newProduct == null)
        {
            throw new KeyNotFoundException($"Proizvod sa ID-jem {shipment.ProductId} ne postoji.");
        }

        var newZone = _store.WarehouseZones.FirstOrDefault(z => z.Id == shipment.WarehouseZoneId);
        if (newZone == null)
        {
            throw new KeyNotFoundException($"Magacinska zona sa ID-jem {shipment.WarehouseZoneId} ne postoji.");
        }

        if (_store.StockShipments.Any(s => s.Id != id && s.ReferenceCode.Equals(shipment.ReferenceCode.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Druga posiljka sa unetom referencom vec postoji.");
        }

        var oldProduct = _store.Products.FirstOrDefault(p => p.Id == existing.ProductId);
        if (oldProduct == null)
        {
            throw new KeyNotFoundException($"Postojeci proizvod sa ID-jem {existing.ProductId} ne postoji.");
        }

        var oldZone = _store.WarehouseZones.FirstOrDefault(z => z.Id == existing.WarehouseZoneId);
        if (oldZone == null)
        {
            throw new KeyNotFoundException($"Postojeca magacinska zona sa ID-jem {existing.WarehouseZoneId} ne postoji.");
        }

        var projectedProductQuantities = new Dictionary<int, int>
        {
            [oldProduct.Id] = oldProduct.Quantity
        };
        if (!projectedProductQuantities.ContainsKey(newProduct.Id))
        {
            projectedProductQuantities[newProduct.Id] = newProduct.Quantity;
        }

        var projectedZoneOccupancies = new Dictionary<int, int>
        {
            [oldZone.Id] = oldZone.CurrentOccupancy
        };
        if (!projectedZoneOccupancies.ContainsKey(newZone.Id))
        {
            projectedZoneOccupancies[newZone.Id] = newZone.CurrentOccupancy;
        }

        if (existing.Type.Equals("IN", StringComparison.OrdinalIgnoreCase))
        {
            projectedProductQuantities[oldProduct.Id] -= existing.Quantity;
            projectedZoneOccupancies[oldZone.Id] -= existing.Quantity;
        }
        else
        {
            projectedProductQuantities[oldProduct.Id] += existing.Quantity;
            projectedZoneOccupancies[oldZone.Id] += existing.Quantity;
        }

        if (normalizedType == "IN")
        {
            projectedProductQuantities[newProduct.Id] += shipment.Quantity;
            projectedZoneOccupancies[newZone.Id] += shipment.Quantity;
        }
        else
        {
            projectedProductQuantities[newProduct.Id] -= shipment.Quantity;
            projectedZoneOccupancies[newZone.Id] -= shipment.Quantity;
        }

        foreach (var entry in projectedProductQuantities)
        {
            if (entry.Value < 0)
            {
                throw new InvalidOperationException("Izmena posiljke bi dovela do negativne kolicine proizvoda na stanju.");
            }
        }

        foreach (var entry in projectedZoneOccupancies)
        {
            var targetZone = entry.Key == oldZone.Id ? oldZone : newZone;
            if (entry.Value < 0)
            {
                throw new InvalidOperationException("Izmena posiljke bi dovela do negativne popunjenosti magacinske zone.");
            }

            if (entry.Value > targetZone.MaxCapacity)
            {
                throw new InvalidOperationException("Izmena posiljke bi prekoracila maksimalni kapacitet magacinske zone.");
            }
        }

        oldProduct.Quantity = projectedProductQuantities[oldProduct.Id];
        newProduct.Quantity = projectedProductQuantities[newProduct.Id];
        oldZone.CurrentOccupancy = projectedZoneOccupancies[oldZone.Id];
        newZone.CurrentOccupancy = projectedZoneOccupancies[newZone.Id];

        existing.ReferenceCode = shipment.ReferenceCode.Trim().ToUpperInvariant();
        existing.ProductId = shipment.ProductId;
        existing.WarehouseZoneId = shipment.WarehouseZoneId;
        existing.Type = normalizedType;
        existing.Quantity = shipment.Quantity;
        existing.Status = normalizedStatus;

        _store.SaveChanges();
        return existing;
    }

    public bool Delete(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID posiljke mora biti pozitivan broj.");
        }

        var existing = _store.StockShipments.FirstOrDefault(s => s.Id == id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Posiljka sa ID-jem {id} ne postoji.");
        }

        if (existing.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Nije moguce obrisati posiljku koja je vec zavrsena (Completed).");
        }

        var product = _store.Products.FirstOrDefault(p => p.Id == existing.ProductId);
        var zone = _store.WarehouseZones.FirstOrDefault(z => z.Id == existing.WarehouseZoneId);
        if (product == null || zone == null)
        {
            throw new InvalidOperationException("Vezani proizvod ili magacinska zona ne postoje.");
        }

        if (existing.Type.Equals("IN", StringComparison.OrdinalIgnoreCase))
        {
            if (product.Quantity < existing.Quantity || zone.CurrentOccupancy < existing.Quantity)
            {
                throw new InvalidOperationException("Nije moguce obrisati prijemnu posiljku jer bi stanje postalo negativno.");
            }

            product.Quantity -= existing.Quantity;
            zone.CurrentOccupancy -= existing.Quantity;
        }
        else
        {
            if (zone.CurrentOccupancy + existing.Quantity > zone.MaxCapacity)
            {
                throw new InvalidOperationException("Nije moguce obrisati otpremnu posiljku jer bi prekoracila kapacitet zone.");
            }

            product.Quantity += existing.Quantity;
            zone.CurrentOccupancy += existing.Quantity;
        }

        _store.StockShipments.Remove(existing);
        _store.SaveChanges();
        return true;
    }

    private static (string Type, string Status) ValidateShipment(StockShipment? shipment)
    {
        if (shipment == null)
        {
            throw new ArgumentNullException(nameof(shipment), "Podaci o posiljci su obavezni.");
        }

        if (string.IsNullOrWhiteSpace(shipment.ReferenceCode) || shipment.ReferenceCode.Trim().Length < 3 || shipment.ReferenceCode.Trim().Length > 30)
        {
            throw new ArgumentException("Referentni kod posiljke mora imati izmedju 3 i 30 karaktera.");
        }

        if (shipment.ProductId <= 0)
        {
            throw new ArgumentException("ID proizvoda mora biti pozitivan broj.");
        }

        if (shipment.WarehouseZoneId <= 0)
        {
            throw new ArgumentException("ID magacinske zone mora biti pozitivan broj.");
        }

        var normalizedType = AllowedTypes.FirstOrDefault(t =>
            t.Equals(shipment.Type?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (normalizedType == null)
        {
            throw new ArgumentException("Tip posiljke mora biti IN ili OUT.");
        }

        if (shipment.Quantity <= 0 || shipment.Quantity > 10000)
        {
            throw new ArgumentException("Kolicina posiljke mora biti izmedju 1 i 10000.");
        }

        var normalizedStatus = AllowedStatuses.FirstOrDefault(s =>
            s.Equals(shipment.Status?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (normalizedStatus == null)
        {
            throw new ArgumentException("Status posiljke mora biti Pending ili Completed.");
        }

        return (normalizedType, normalizedStatus);
    }
}
