using WarehouseApp.Data;
using WarehouseApp.Models;

namespace WarehouseApp.Services;

public class WarehouseZoneService : IWarehouseZoneService
{
    private static readonly string[] AllowedTemperatureTypes = { "Ambient", "Cold", "Frozen" };
    private readonly WarehouseStore _store;

    public WarehouseZoneService(WarehouseStore store)
    {
        _store = store;
    }

    public List<WarehouseZone> GetAll(string? temperatureType = null)
    {
        if (temperatureType != null)
        {
            if (temperatureType.Length > 30)
            {
                throw new ArgumentException("Tip temperature ne sme biti duzi od 30 karaktera.");
            }

            var trimmed = temperatureType.Trim();
            if (!string.IsNullOrEmpty(trimmed))
            {
                var normalized = AllowedTemperatureTypes.FirstOrDefault(t => t.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
                if (normalized == null)
                {
                    throw new InvalidOperationException("Tip temperature mora biti Ambient, Cold ili Frozen.");
                }

                return _store.WarehouseZones
                    .Where(z => z.TemperatureType.Equals(normalized, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(z => z.Id)
                    .ToList();
            }
        }

        return _store.WarehouseZones.OrderBy(z => z.Id).ToList();
    }

    public WarehouseZone GetById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID magacinske zone mora biti pozitivan broj.");
        }

        var zone = _store.WarehouseZones.FirstOrDefault(z => z.Id == id);
        if (zone == null)
        {
            throw new KeyNotFoundException($"Magacinska zona sa ID-jem {id} ne postoji.");
        }

        return zone;
    }

    public WarehouseZone Create(WarehouseZone zone)
    {
        var normalizedTemp = ValidateZone(zone);

        if (_store.WarehouseZones.Any(z => z.Code.Equals(zone.Code.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Magacinska zona sa unetim kodom vec postoji.");
        }

        if (_store.WarehouseZones.Any(z => z.Name.Equals(zone.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Magacinska zona sa unetim nazivom vec postoji.");
        }

        var created = new WarehouseZone
        {
            Id = _store.GetNextWarehouseZoneId(),
            Code = zone.Code.Trim().ToUpperInvariant(),
            Name = zone.Name.Trim(),
            TemperatureType = normalizedTemp,
            MaxCapacity = zone.MaxCapacity,
            CurrentOccupancy = zone.CurrentOccupancy
        };

        _store.WarehouseZones.Add(created);
        _store.SaveChanges();
        return created;
    }

    public WarehouseZone Update(int id, WarehouseZone zone)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID magacinske zone mora biti pozitivan broj.");
        }

        var normalizedTemp = ValidateZone(zone);

        var existing = _store.WarehouseZones.FirstOrDefault(z => z.Id == id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Magacinska zona sa ID-jem {id} ne postoji.");
        }

        if (_store.WarehouseZones.Any(z => z.Id != id && z.Code.Equals(zone.Code.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Druga magacinska zona sa unetim kodom vec postoji.");
        }

        if (_store.WarehouseZones.Any(z => z.Id != id && z.Name.Equals(zone.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Druga magacinska zona sa unetim nazivom vec postoji.");
        }

        if (zone.MaxCapacity < existing.CurrentOccupancy)
        {
            throw new InvalidOperationException("Maksimalan kapacitet ne moze biti manji od trenutne popunjenosti zone.");
        }

        existing.Code = zone.Code.Trim().ToUpperInvariant();
        existing.Name = zone.Name.Trim();
        existing.TemperatureType = normalizedTemp;
        existing.MaxCapacity = zone.MaxCapacity;

        _store.SaveChanges();
        return existing;
    }

    public bool Delete(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "ID magacinske zone mora biti pozitivan broj.");
        }

        var existing = _store.WarehouseZones.FirstOrDefault(z => z.Id == id);
        if (existing == null)
        {
            throw new KeyNotFoundException($"Magacinska zona sa ID-jem {id} ne postoji.");
        }

        if (existing.CurrentOccupancy > 0)
        {
            throw new InvalidOperationException("Nije moguce obrisati zonu dok je trenutna popunjenost veca od 0.");
        }

        if (_store.StockShipments.Any(s => s.WarehouseZoneId == id))
        {
            throw new InvalidOperationException("Nije moguce obrisati magacinsku zonu koja ima evidentirane posiljke.");
        }

        _store.WarehouseZones.Remove(existing);
        _store.SaveChanges();
        return true;
    }

    private static string ValidateZone(WarehouseZone? zone)
    {
        if (zone == null)
        {
            throw new ArgumentNullException(nameof(zone), "Podaci o magacinskoj zoni su obavezni.");
        }

        if (string.IsNullOrWhiteSpace(zone.Code) || zone.Code.Trim().Length < 2 || zone.Code.Trim().Length > 20)
        {
            throw new ArgumentException("Kod zone mora imati izmedju 2 i 20 karaktera.");
        }

        if (string.IsNullOrWhiteSpace(zone.Name) || zone.Name.Trim().Length < 2 || zone.Name.Trim().Length > 100)
        {
            throw new ArgumentException("Naziv zone mora imati izmedju 2 i 100 karaktera.");
        }

        var normalizedTemp = AllowedTemperatureTypes.FirstOrDefault(t =>
            t.Equals(zone.TemperatureType?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (normalizedTemp == null)
        {
            throw new ArgumentException("Tip temperature mora biti Ambient, Cold ili Frozen.");
        }

        if (zone.MaxCapacity <= 0 || zone.MaxCapacity > 100000)
        {
            throw new ArgumentException("Maksimalan kapacitet zone mora biti izmedju 1 i 100000.");
        }

        if (zone.CurrentOccupancy < 0 || zone.CurrentOccupancy > zone.MaxCapacity)
        {
            throw new ArgumentException("Trenutna popunjenost mora biti izmedju 0 i maksimalnog kapaciteta zone.");
        }

        return normalizedTemp;
    }
}
