using Diploma1.Application.Audit;
using Diploma1.Infrastructure.Audit;

namespace Diploma1.UnitTests.Infrastructure;

/// <summary>
/// Тесты для InMemoryAuditService.
/// </summary>
public class InMemoryAuditServiceTests
{
    private readonly InMemoryAuditService _sut = new();

    [Fact]
    public void Log_Entry_ShouldStoreAndReturnViaGetAll()
    {
        var entry = CreateEntry();

        _sut.Log(entry);

        var all = _sut.GetAll();
        Assert.Single(all);
        Assert.Equal(entry.Id, all[0].Id);
    }

    [Fact]
    public void Log_SimplifiedSignature_ShouldCreateAndStoreEntry()
    {
        _sut.Log("admin@test.com", "Админ", AuditActionType.Create,
            AuditEntityCategory.Employee, Guid.NewGuid(), "Создание сотрудника");

        Assert.Equal(1, _sut.GetTotalCount());
    }

    [Fact]
    public void GetByEntity_ShouldReturnMatchingEntries()
    {
        var entityId = Guid.NewGuid();
        _sut.Log(CreateEntry(entityCategory: AuditEntityCategory.Employee, entityId: entityId));
        _sut.Log(CreateEntry(entityCategory: AuditEntityCategory.Briefing, entityId: Guid.NewGuid()));
        _sut.Log(CreateEntry(entityCategory: AuditEntityCategory.Employee, entityId: entityId));

        var results = _sut.GetByEntity(AuditEntityCategory.Employee, entityId);

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void GetByUser_ShouldReturnMatchingEntries_CaseInsensitive()
    {
        _sut.Log(CreateEntry(userEmail: "User@Test.COM"));
        _sut.Log(CreateEntry(userEmail: "other@test.com"));

        var results = _sut.GetByUser("user@test.com");

        Assert.Single(results);
    }

    [Fact]
    public void GetByDateRange_ShouldReturnMatchingEntries()
    {
        var entry1 = CreateEntry();
        entry1.Timestamp = new DateTime(2025, 1, 15);
        var entry2 = CreateEntry();
        entry2.Timestamp = new DateTime(2025, 3, 15);
        var entry3 = CreateEntry();
        entry3.Timestamp = new DateTime(2025, 6, 15);

        _sut.Log(entry1);
        _sut.Log(entry2);
        _sut.Log(entry3);

        var results = _sut.GetByDateRange(new DateTime(2025, 1, 1), new DateTime(2025, 4, 1));

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void GetByAction_ShouldReturnMatchingEntries()
    {
        _sut.Log(CreateEntry(action: AuditActionType.Create));
        _sut.Log(CreateEntry(action: AuditActionType.Delete));
        _sut.Log(CreateEntry(action: AuditActionType.Create));

        var results = _sut.GetByAction(AuditActionType.Create);

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void GetTotalCount_ShouldReturnCorrectCount()
    {
        _sut.Log(CreateEntry());
        _sut.Log(CreateEntry());
        _sut.Log(CreateEntry());

        Assert.Equal(3, _sut.GetTotalCount());
    }

    [Fact]
    public void GetAll_Empty_ShouldReturnEmptyList()
    {
        var all = _sut.GetAll();

        Assert.Empty(all);
    }

    private static AuditEntry CreateEntry(
        string userEmail = "test@test.com",
        AuditActionType action = AuditActionType.Access,
        AuditEntityCategory entityCategory = AuditEntityCategory.Employee,
        Guid? entityId = null)
    {
        return new AuditEntry
        {
            Id = Guid.NewGuid(),
            Timestamp = DateTime.UtcNow,
            UserEmail = userEmail,
            UserName = "Тестовый пользователь",
            Action = action,
            EntityCategory = entityCategory,
            EntityId = entityId ?? Guid.NewGuid(),
            Description = "Тестовое событие"
        };
    }
}
