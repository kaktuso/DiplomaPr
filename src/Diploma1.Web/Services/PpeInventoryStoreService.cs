namespace Diploma1.Web.Services;

public class PpeInventoryStoreService
{
    private readonly List<PpeInventoryItem> _items = new();

    public IReadOnlyList<PpeInventoryItem> GetAll() => _items.OrderByDescending(x => x.InventoryDate).ToList();

    public void Add(PpeInventoryItem item)
    {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        _items.Add(item);
    }
}

public class PpeInventoryItem
{
    public Guid Id { get; set; }
    public string Department { get; set; } = string.Empty;
    public string ResponsibleName { get; set; } = string.Empty;
    public string ResponsibleEmail { get; set; } = string.Empty;
    public DateTime InventoryDate { get; set; }
    public string Conclusion { get; set; } = string.Empty;
    public int TotalItems { get; set; }
    public int DefectiveItems { get; set; }
}
