namespace Diploma1.Domain.Events;

/// <summary>
/// Событие: справка (сертификат) отправлена на рассмотрение.
/// </summary>
public sealed class CertificateSubmittedEvent : DomainEvent
{
    public Guid CertificateId { get; }
    public string EmployeeEmail { get; }
    public string EmployeeUserName { get; }
    public string Title { get; }
    public DateTime? ExpiryDate { get; }

    public CertificateSubmittedEvent(
        Guid certificateId,
        string employeeEmail,
        string employeeUserName,
        string title,
        DateTime? expiryDate)
    {
        CertificateId = certificateId;
        EmployeeEmail = employeeEmail;
        EmployeeUserName = employeeUserName;
        Title = title;
        ExpiryDate = expiryDate;
    }

    public override string ToString()
        => $"CertificateSubmitted: Id={CertificateId}, User={EmployeeUserName}, " +
           $"Title={Title}, Expiry={ExpiryDate:O}";
}

/// <summary>
/// Событие: справка подтверждена инженером.
/// </summary>
public sealed class CertificateApprovedEvent : DomainEvent
{
    public Guid CertificateId { get; }
    public string Title { get; }
    public string EmployeeEmail { get; }

    public CertificateApprovedEvent(
        Guid certificateId,
        string title,
        string employeeEmail)
    {
        CertificateId = certificateId;
        Title = title;
        EmployeeEmail = employeeEmail;
    }

    public override string ToString()
        => $"CertificateApproved: Id={CertificateId}, Title={Title}, Employee={EmployeeEmail}";
}

/// <summary>
/// Событие: справка удалена.
/// </summary>
public sealed class CertificateDeletedEvent : DomainEvent
{
    public Guid CertificateId { get; }
    public string Title { get; }
    public string DeletedByEmail { get; }

    public CertificateDeletedEvent(
        Guid certificateId,
        string title,
        string deletedByEmail)
    {
        CertificateId = certificateId;
        Title = title;
        DeletedByEmail = deletedByEmail;
    }

    public override string ToString()
        => $"CertificateDeleted: Id={CertificateId}, Title={Title}, By={DeletedByEmail}";
}

/// <summary>
/// Событие: загружен нормативный документ.
/// </summary>
public sealed class DocumentUploadedEvent : DomainEvent
{
    public Guid DocumentId { get; }
    public string Title { get; }
    public string FileName { get; }
    public long FileSizeBytes { get; }

    public DocumentUploadedEvent(
        Guid documentId,
        string title,
        string fileName,
        long fileSizeBytes)
    {
        DocumentId = documentId;
        Title = title;
        FileName = fileName;
        FileSizeBytes = fileSizeBytes;
    }

    public override string ToString()
        => $"DocumentUploaded: Id={DocumentId}, Title={Title}, File={FileName}, Size={FileSizeBytes}";
}

/// <summary>
/// Событие: нормативный документ удалён.
/// </summary>
public sealed class DocumentDeletedEvent : DomainEvent
{
    public Guid DocumentId { get; }
    public string Title { get; }

    public DocumentDeletedEvent(
        Guid documentId,
        string title)
    {
        DocumentId = documentId;
        Title = title;
    }

    public override string ToString()
        => $"DocumentDeleted: Id={DocumentId}, Title={Title}";
}
