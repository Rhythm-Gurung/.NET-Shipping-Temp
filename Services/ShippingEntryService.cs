using ShippingMail.Models;

namespace ShippingMail.Services;

public class ShippingEntryService
{
    private readonly List<ShippingEntry> _entries = new();

    public List<ShippingEntry> GetAllEntries()
    {
        return _entries.OrderByDescending(e => e.CreatedDate).ToList();
    }

    public ShippingEntry? GetEntryById(Guid id)
    {
        return _entries.FirstOrDefault(e => e.Id == id);
    }

    public void AddEntry(ShippingEntry entry)
    {
        entry.Id = Guid.NewGuid();
        entry.CreatedDate = DateTime.Now;
        entry.TrackingNumber = GenerateTrackingNumber();
        _entries.Add(entry);
    }

    public void UpdateEntry(ShippingEntry entry)
    {
        var existingEntry = _entries.FirstOrDefault(e => e.Id == entry.Id);
        if (existingEntry != null)
        {
            var index = _entries.IndexOf(existingEntry);
            _entries[index] = entry;
        }
    }

    public void DeleteEntry(Guid id)
    {
        var entry = _entries.FirstOrDefault(e => e.Id == id);
        if (entry != null)
        {
            _entries.Remove(entry);
        }
    }

    public List<ShippingEntry> SearchEntries(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return GetAllEntries();

        searchTerm = searchTerm.ToLower();
        return _entries.Where(e =>
            e.SenderName.ToLower().Contains(searchTerm) ||
            e.ReceiverName.ToLower().Contains(searchTerm) ||
            e.TrackingNumber.ToLower().Contains(searchTerm) ||
            e.SenderCity.ToLower().Contains(searchTerm) ||
            e.ReceiverCity.ToLower().Contains(searchTerm)
        ).OrderByDescending(e => e.CreatedDate).ToList();
    }

    private string GenerateTrackingNumber()
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd");
        var random = new Random().Next(100000, 999999);
        return $"SM{timestamp}{random}";
    }
}
