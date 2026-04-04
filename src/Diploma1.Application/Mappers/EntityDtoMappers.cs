using Diploma1.Application.DTO;
using Diploma1.Domain.Entities;
using Diploma1.Domain.ValueObjects;

namespace Diploma1.Application.Mappers;

/// <summary>
/// Маппер между сущностью Employee и EmployeeDto.
/// </summary>
public static class EmployeeMapper
{
    /// <summary>
    /// Преобразует доменную сущность Employee в DTO.
    /// </summary>
    public static EmployeeDto ToDto(Employee entity)
    {
        return new EmployeeDto
        {
            Id = entity.Id,
            FirstName = entity.FullName.FirstName,
            LastName = entity.FullName.LastName,
            MiddleName = entity.FullName.MiddleName,
            Email = entity.Email.Value,
            Position = entity.Position,
            DepartmentId = entity.DepartmentId,
            WorkplaceId = entity.WorkplaceId,
            Role = entity.Role,
            AssignedEngineerId = entity.AssignedEngineerId
        };
    }

    /// <summary>
    /// Преобразует DTO обратно в доменную сущность Employee.
    /// </summary>
    public static Employee ToEntity(EmployeeDto dto)
    {
        return new Employee
        {
            Id = dto.Id,
            FullName = new FullName(dto.FirstName, dto.LastName, dto.MiddleName),
            Email = Email.Create(dto.Email),
            Position = dto.Position,
            DepartmentId = dto.DepartmentId,
            WorkplaceId = dto.WorkplaceId,
            Role = dto.Role,
            AssignedEngineerId = dto.AssignedEngineerId
        };
    }

    /// <summary>
    /// Обновляет существующую сущность из DTO (без замены Id).
    /// </summary>
    public static void UpdateEntity(Employee entity, EmployeeDto dto)
    {
        entity.FullName = new FullName(dto.FirstName, dto.LastName, dto.MiddleName);
        entity.Email = Email.Create(dto.Email);
        entity.Position = dto.Position;
        entity.DepartmentId = dto.DepartmentId;
        entity.WorkplaceId = dto.WorkplaceId;
        entity.Role = dto.Role;
        entity.AssignedEngineerId = dto.AssignedEngineerId;
    }

    /// <summary>
    /// Преобразует коллекцию сущностей в коллекцию DTO.
    /// </summary>
    public static IReadOnlyList<EmployeeDto> ToDtoList(IEnumerable<Employee> entities)
        => entities.Select(ToDto).ToList();

    /// <summary>
    /// Преобразует коллекцию DTO в коллекцию сущностей.
    /// </summary>
    public static IReadOnlyList<Employee> ToEntityList(IEnumerable<EmployeeDto> dtos)
        => dtos.Select(ToEntity).ToList();
}

/// <summary>
/// Маппер между сущностью Attestation и AttestationDto.
/// </summary>
public static class AttestationMapper
{
    /// <summary>
    /// Преобразует доменную сущность Attestation в DTO.
    /// </summary>
    public static AttestationDto ToDto(Attestation entity)
    {
        return new AttestationDto
        {
            Id = entity.Id,
            EmployeeId = entity.EmployeeId,
            Date = entity.Date,
            Status = entity.Status,
            NextAttemptDate = entity.NextAttemptDate,
            ResponsibleEngineerId = entity.ResponsibleEngineerId,
            ResultDocumentPath = entity.ResultDocumentPath
        };
    }

    /// <summary>
    /// Преобразует DTO обратно в доменную сущность Attestation.
    /// </summary>
    public static Attestation ToEntity(AttestationDto dto)
    {
        return new Attestation
        {
            Id = dto.Id,
            EmployeeId = dto.EmployeeId,
            Date = dto.Date,
            Status = dto.Status,
            NextAttemptDate = dto.NextAttemptDate,
            ResponsibleEngineerId = dto.ResponsibleEngineerId,
            ResultDocumentPath = dto.ResultDocumentPath
        };
    }

    /// <summary>
    /// Обновляет существующую сущность из DTO.
    /// </summary>
    public static void UpdateEntity(Attestation entity, AttestationDto dto)
    {
        entity.EmployeeId = dto.EmployeeId;
        entity.Date = dto.Date;
        entity.Status = dto.Status;
        entity.NextAttemptDate = dto.NextAttemptDate;
        entity.ResponsibleEngineerId = dto.ResponsibleEngineerId;
        entity.ResultDocumentPath = dto.ResultDocumentPath;
    }

    /// <summary>
    /// Преобразует коллекцию сущностей в коллекцию DTO.
    /// </summary>
    public static IReadOnlyList<AttestationDto> ToDtoList(IEnumerable<Attestation> entities)
        => entities.Select(ToDto).ToList();

    /// <summary>
    /// Создаёт строку для отображения в таблице аттестаций (IndexRow) из сущностей.
    /// </summary>
    public static AttestationIndexRowDto ToIndexRow(
        Attestation attestation,
        Employee employee,
        Employee? responsibleEngineer,
        int? scorePercent,
        DateTime? currentValidUntil)
    {
        return new AttestationIndexRowDto
        {
            Id = attestation.Id,
            EmployeeId = attestation.EmployeeId,
            EmployeeFullName = $"{employee.FullName.FirstName} {employee.FullName.LastName}",
            ResponsibleEngineerFullName = responsibleEngineer is not null
                ? $"{responsibleEngineer.FullName.FirstName} {responsibleEngineer.FullName.LastName}"
                : "-",
            Date = attestation.Date,
            Status = attestation.Status,
            ScorePercent = scorePercent,
            CurrentValidUntil = currentValidUntil
        };
    }
}

/// <summary>
/// Маппер между сущностью MonitoringRecord и MonitoringRecordDto.
/// </summary>
public static class MonitoringRecordMapper
{
    /// <summary>
    /// Преобразует доменную сущность MonitoringRecord в DTO.
    /// </summary>
    public static MonitoringRecordDto ToDto(MonitoringRecord entity)
    {
        return new MonitoringRecordDto
        {
            Id = entity.Id,
            EmployeeId = entity.EmployeeId,
            Date = entity.Date,
            Temperature = entity.Temperature,
            Illumination = entity.Illumination,
            Noise = entity.Noise,
            Humidity = entity.Humidity,
            HazardFactors = entity.HazardFactors,
            IsViolation = entity.IsViolation,
            ViolationDescription = entity.ViolationDescription
        };
    }

    /// <summary>
    /// Преобразует DTO обратно в доменную сущность MonitoringRecord.
    /// </summary>
    public static MonitoringRecord ToEntity(MonitoringRecordDto dto)
    {
        return new MonitoringRecord
        {
            Id = dto.Id,
            EmployeeId = dto.EmployeeId,
            Date = dto.Date,
            Temperature = dto.Temperature,
            Illumination = dto.Illumination,
            Noise = dto.Noise,
            Humidity = dto.Humidity,
            HazardFactors = dto.HazardFactors,
            IsViolation = dto.IsViolation,
            ViolationDescription = dto.ViolationDescription
        };
    }

    /// <summary>
    /// Обновляет существующую сущность из DTO.
    /// </summary>
    public static void UpdateEntity(MonitoringRecord entity, MonitoringRecordDto dto)
    {
        entity.EmployeeId = dto.EmployeeId;
        entity.Date = dto.Date;
        entity.Temperature = dto.Temperature;
        entity.Illumination = dto.Illumination;
        entity.Noise = dto.Noise;
        entity.Humidity = dto.Humidity;
        entity.HazardFactors = dto.HazardFactors;
        entity.IsViolation = dto.IsViolation;
        entity.ViolationDescription = dto.ViolationDescription;
    }

    /// <summary>
    /// Преобразует коллекцию сущностей в коллекцию DTO.
    /// </summary>
    public static IReadOnlyList<MonitoringRecordDto> ToDtoList(IEnumerable<MonitoringRecord> entities)
        => entities.Select(ToDto).ToList();
}
