namespace Diploma1.Web.Services;

public class TestResultStoreService
{
    private readonly string _filePath;
    private readonly object _sync = new();
    private readonly List<TestResultItem> _results = new();

    public TestResultStoreService(IWebHostEnvironment environment)
    {
        var dataDir = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataDir);
        _filePath = Path.Combine(dataDir, "test-results.json");

        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            if (!string.IsNullOrWhiteSpace(json))
            {
                var saved = System.Text.Json.JsonSerializer.Deserialize<List<TestResultItem>>(json);
                if (saved is { Count: > 0 })
                    _results.AddRange(saved);
            }
        }
    }

    public void Add(TestResultItem item)
    {
        lock (_sync)
        {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        item.Date = item.Date == default ? DateTime.UtcNow : item.Date;
        _results.Add(item);
            Save();
        }
    }

    public IReadOnlyList<TestResultItem> GetAll()
    {
        lock (_sync)
        {
            return _results.OrderByDescending(x => x.Date).ToList();
        }
    }

    public TestResultItem? GetLatestForEmployee(Guid employeeId)
    {
        lock (_sync)
        {
            return _results
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.Date)
                .FirstOrDefault();
        }
    }

    private void Save()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(_results);
        File.WriteAllText(_filePath, json);
    }
}

public class TestResultItem
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Correct { get; set; }
    public int Total { get; set; }
    public int ScorePercent => Total == 0 ? 0 : (int)Math.Round((double)Correct * 100 / Total);
    public bool Passed => ScorePercent >= 70;
    public DateTime Date { get; set; }
}
