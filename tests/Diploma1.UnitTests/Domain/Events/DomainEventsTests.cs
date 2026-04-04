using Diploma1.Domain.Enums;
using Diploma1.Domain.Events;

namespace Diploma1.UnitTests.Domain.Events;

/// <summary>
/// Тесты для доменных событий.
/// </summary>
public class DomainEventsTests
{
    [Fact]
    public void EmployeeCreatedEvent_ShouldStoreAllProperties()
    {
        var id = Guid.NewGuid();
        var evt = new EmployeeCreatedEvent(id, "Иванов Иван", "ivanov@test.com", Role.Employee);

        Assert.Equal(id, evt.EmployeeId);
        Assert.Equal("Иванов Иван", evt.FullName);
        Assert.Equal("ivanov@test.com", evt.Email);
        Assert.Equal(Role.Employee, evt.Role);
        Assert.True(evt.OccurredOn <= DateTime.UtcNow);
    }

    [Fact]
    public void AttestationStatusChangedEvent_ShouldStoreAllProperties()
    {
        var attId = Guid.NewGuid();
        var empId = Guid.NewGuid();
        var evt = new AttestationStatusChangedEvent(
            attId, empId, AttestationStatus.NotStarted, AttestationStatus.Passed);

        Assert.Equal(attId, evt.AttestationId);
        Assert.Equal(empId, evt.EmployeeId);
        Assert.Equal(AttestationStatus.NotStarted, evt.OldStatus);
        Assert.Equal(AttestationStatus.Passed, evt.NewStatus);
    }

    [Fact]
    public void BriefingCompletedEvent_ShouldStoreAllProperties()
    {
        var id = Guid.NewGuid();
        var evt = new BriefingCompletedEvent(id, "Вводный инструктаж", "ИТ", "Вводный", "admin@test.com", DateTime.UtcNow);

        Assert.Equal(id, evt.BriefingId);
        Assert.Equal("Вводный инструктаж", evt.Title);
        Assert.Equal("admin@test.com", evt.CompletedBy);
    }

    [Fact]
    public void WorkplaceViolationDetectedEvent_ShouldStoreViolations()
    {
        var wpId = Guid.NewGuid();
        var recId = Guid.NewGuid();
        var violations = new List<string> { "Температура выше нормы", "Шум выше нормы" };

        var evt = new WorkplaceViolationDetectedEvent(wpId, recId, violations);

        Assert.Equal(wpId, evt.WorkplaceId);
        Assert.Equal(recId, evt.MonitoringRecordId);
        Assert.Equal(2, evt.Violations.Count);
    }

    [Fact]
    public void DomainEventBase_OccurredOn_ShouldBeSetAutomatically()
    {
        var before = DateTime.UtcNow;
        var evt = new EmployeeCreatedEvent(Guid.NewGuid(), "Test", "test@test.com", Role.Employee);
        var after = DateTime.UtcNow;

        Assert.True(evt.OccurredOn >= before.AddSeconds(-1));
        Assert.True(evt.OccurredOn <= after.AddSeconds(1));
    }
}
