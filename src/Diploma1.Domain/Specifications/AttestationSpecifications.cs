using Diploma1.Domain.Entities;
using Diploma1.Domain.Enums;

namespace Diploma1.Domain.Specifications;

/// <summary>
/// Спецификация: аттестация имеет указанный статус.
/// </summary>
public sealed class AttestationWithStatusSpecification : Specification<Attestation>
{
    private readonly AttestationStatus _status;

    public AttestationWithStatusSpecification(AttestationStatus status)
    {
        _status = status;
    }

    public override bool IsSatisfiedBy(Attestation entity)
        => entity.Status == _status;
}

/// <summary>
/// Спецификация: аттестация назначена указанному сотруднику.
/// </summary>
public sealed class AttestationForEmployeeSpecification : Specification<Attestation>
{
    private readonly Guid _employeeId;

    public AttestationForEmployeeSpecification(Guid employeeId)
    {
        _employeeId = employeeId;
    }

    public override bool IsSatisfiedBy(Attestation entity)
        => entity.EmployeeId == _employeeId;
}

/// <summary>
/// Спецификация: аттестация назначена на дату в указанном диапазоне.
/// </summary>
public sealed class AttestationInDateRangeSpecification : Specification<Attestation>
{
    private readonly DateTime _from;
    private readonly DateTime _to;

    public AttestationInDateRangeSpecification(DateTime from, DateTime to)
    {
        _from = from.Date;
        _to = to.Date;
    }

    public override bool IsSatisfiedBy(Attestation entity)
        => entity.Date.Date >= _from && entity.Date.Date <= _to;
}

/// <summary>
/// Спецификация: аттестация просрочена (статус InProgress и дата в прошлом).
/// </summary>
public sealed class AttestationOverdueSpecification : Specification<Attestation>
{
    public override bool IsSatisfiedBy(Attestation entity)
        => entity.Status == AttestationStatus.InProgress && entity.Date.Date < DateTime.Today;
}

/// <summary>
/// Спецификация: аттестация с назначенным ответственным инженером.
/// </summary>
public sealed class AttestationWithResponsibleEngineerSpecification : Specification<Attestation>
{
    private readonly Guid _engineerId;

    public AttestationWithResponsibleEngineerSpecification(Guid engineerId)
    {
        _engineerId = engineerId;
    }

    public override bool IsSatisfiedBy(Attestation entity)
        => entity.ResponsibleEngineerId.HasValue && entity.ResponsibleEngineerId.Value == _engineerId;
}

/// <summary>
/// Спецификация: аттестация успешно пройдена.
/// </summary>
public sealed class AttestationPassedSpecification : Specification<Attestation>
{
    public override bool IsSatisfiedBy(Attestation entity)
        => entity.Status == AttestationStatus.Passed;
}

/// <summary>
/// Спецификация: аттестация не пройдена.
/// </summary>
public sealed class AttestationFailedSpecification : Specification<Attestation>
{
    public override bool IsSatisfiedBy(Attestation entity)
        => entity.Status == AttestationStatus.Failed;
}

/// <summary>
/// Спецификация: аттестация с разрешённой повторной попыткой (NextAttemptDate наступил).
/// </summary>
public sealed class AttestationRetryAvailableSpecification : Specification<Attestation>
{
    public override bool IsSatisfiedBy(Attestation entity)
        => entity.Status == AttestationStatus.Failed
           && entity.NextAttemptDate.HasValue
           && entity.NextAttemptDate.Value <= DateTime.UtcNow;
}
