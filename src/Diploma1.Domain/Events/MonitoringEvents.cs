namespace Diploma1.Domain.Events;

/// <summary>
/// Событие: создана запись мониторинга условий труда.
/// </summary>
public sealed class MonitoringRecordCreatedEvent : DomainEvent
{
    public Guid RecordId { get; }
    public Guid EmployeeId { get; }
    public double Temperature { get; }
    public double Illumination { get; }
    public double Noise { get; }
    public double Humidity { get; }
    public bool IsViolation { get; }
    public string ViolationDescription { get; }

    public MonitoringRecordCreatedEvent(
        Guid recordId,
        Guid employeeId,
        double temperature,
        double illumination,
        double noise,
        double humidity,
        bool isViolation,
        string violationDescription)
    {
        RecordId = recordId;
        EmployeeId = employeeId;
        Temperature = temperature;
        Illumination = illumination;
        Noise = noise;
        Humidity = humidity;
        IsViolation = isViolation;
        ViolationDescription = violationDescription;
    }

    public override string ToString()
        => $"MonitoringRecordCreated: Id={RecordId}, Employee={EmployeeId}, " +
           $"Temp={Temperature}, Illum={Illumination}, Noise={Noise}, Humidity={Humidity}, " +
           $"Violation={IsViolation}";
}

/// <summary>
/// Событие: обнаружено нарушение нормативов при мониторинге.
/// </summary>
public sealed class MonitoringViolationDetectedEvent : DomainEvent
{
    public Guid RecordId { get; }
    public Guid EmployeeId { get; }
    public string ViolationDescription { get; }
    public double Temperature { get; }
    public double Illumination { get; }
    public double Noise { get; }
    public double Humidity { get; }

    public MonitoringViolationDetectedEvent(
        Guid recordId,
        Guid employeeId,
        string violationDescription,
        double temperature,
        double illumination,
        double noise,
        double humidity)
    {
        RecordId = recordId;
        EmployeeId = employeeId;
        ViolationDescription = violationDescription;
        Temperature = temperature;
        Illumination = illumination;
        Noise = noise;
        Humidity = humidity;
    }

    public override string ToString()
        => $"MonitoringViolationDetected: Record={RecordId}, Employee={EmployeeId}, " +
           $"Violation={ViolationDescription}";
}
