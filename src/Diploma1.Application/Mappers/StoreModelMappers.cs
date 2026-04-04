using Diploma1.Application.DTO;
using Diploma1.Application.StoreModels;
using Diploma1.Domain.Enums;

namespace Diploma1.Application.Mappers;

/// <summary>
/// Маппер между StoreModel инструктажа и связанными DTO.
/// </summary>
public static class BriefingMapper
{
    /// <summary>
    /// Преобразует BriefingItem в данные для отчёта (BriefingReportData).
    /// </summary>
    public static BriefingReportData ToReportData(BriefingItem item)
    {
        return new BriefingReportData
        {
            Title = item.Title,
            Department = item.Department,
            Date = item.Date,
            Instructor = item.Instructor,
            CompletedAt = item.CompletedAt,
            CompletedBy = item.CompletedBy
        };
    }

    /// <summary>
    /// Преобразует коллекцию BriefingItem в данные для отчёта.
    /// </summary>
    public static IReadOnlyList<BriefingReportData> ToReportDataList(IEnumerable<BriefingItem> items)
        => items.Select(ToReportData).ToList();

    /// <summary>
    /// Создаёт BriefingItem из параметров назначения.
    /// </summary>
    public static BriefingItem CreateFromAssignment(
        string title,
        string briefingType,
        string department,
        DateTime date,
        string instructorName,
        string instructorEmail)
    {
        return new BriefingItem
        {
            Id = Guid.NewGuid(),
            Title = title,
            BriefingType = briefingType,
            Department = department,
            Date = date,
            Instructor = instructorName,
            InstructorEmail = instructorEmail,
            IsCompleted = false,
            CompletedAt = null,
            CompletedBy = null,
            Checklist = CreateDefaultChecklist(briefingType),
            Confirmations = new List<BriefingConfirmation>()
        };
    }

    /// <summary>
    /// Создаёт стандартный чек-лист на основе типа инструктажа.
    /// </summary>
    public static List<BriefingChecklistItem> CreateDefaultChecklist(string briefingType)
    {
        return briefingType switch
        {
            "Вводный" => new List<BriefingChecklistItem>
            {
                new() { Name = "Ознакомление с правилами внутреннего распорядка", IsDone = false },
                new() { Name = "Инструкция по пожарной безопасности", IsDone = false },
                new() { Name = "Инструкция по электробезопасности", IsDone = false },
                new() { Name = "Оказание первой помощи", IsDone = false },
                new() { Name = "Подписание журнала инструктажа", IsDone = false }
            },
            "Первичный" => new List<BriefingChecklistItem>
            {
                new() { Name = "Инструктаж на рабочем месте", IsDone = false },
                new() { Name = "Ознакомление со средствами защиты", IsDone = false },
                new() { Name = "Порядок действий при аварии", IsDone = false },
                new() { Name = "Подписание журнала инструктажа", IsDone = false }
            },
            "Повторный" => new List<BriefingChecklistItem>
            {
                new() { Name = "Повторное ознакомление с инструкциями", IsDone = false },
                new() { Name = "Проверка знаний по охране труда", IsDone = false },
                new() { Name = "Подписание журнала инструктажа", IsDone = false }
            },
            "Внеплановый" => new List<BriefingChecklistItem>
            {
                new() { Name = "Причины проведения внепланового инструктажа", IsDone = false },
                new() { Name = "Ознакомление с новыми требованиями", IsDone = false },
                new() { Name = "Контрольная проверка знаний", IsDone = false },
                new() { Name = "Подписание журнала инструктажа", IsDone = false }
            },
            "Целевой" => new List<BriefingChecklistItem>
            {
                new() { Name = "Описание целевых работ", IsDone = false },
                new() { Name = "Меры безопасности при выполнении", IsDone = false },
                new() { Name = "Подписание наряда-допуска", IsDone = false }
            },
            _ => new List<BriefingChecklistItem>
            {
                new() { Name = "Пункт 1", IsDone = false },
                new() { Name = "Пункт 2", IsDone = false },
                new() { Name = "Подписание журнала", IsDone = false }
            }
        };
    }
}

/// <summary>
/// Маппер между StoreModel медкомиссии и связанными DTO.
/// </summary>
public static class MedicalCommissionMapper
{
    /// <summary>
    /// Преобразует MedicalCommissionItem в MedicalCommissionItem (для отчёта).
    /// </summary>
    public static MedicalCommissionItem ToReportItem(MedicalCommissionItem source)
    {
        return new MedicalCommissionItem
        {
            Id = source.Id,
            CommissionType = source.CommissionType,
            EmployeeId = source.EmployeeId,
            DoctorId = source.DoctorId,
            EmployeeName = source.EmployeeName,
            EmployeeEmail = source.EmployeeEmail,
            WorkplaceName = source.WorkplaceName,
            HasViolations = source.HasViolations,
            DoctorName = source.DoctorName,
            DoctorEmail = source.DoctorEmail,
            CommissionDate = source.CommissionDate,
            ConductedAt = source.ConductedAt,
            NextDueDate = source.NextDueDate,
            Result = source.Result,
            Status = source.Status,
            Conclusion = source.Conclusion,
            CreatedAt = source.CreatedAt
        };
    }

    /// <summary>
    /// Создаёт MedicalCommissionItem из параметров назначения.
    /// </summary>
    public static MedicalCommissionItem CreateFromAssignment(
        string commissionType,
        EmployeeDto employee,
        EmployeeDto doctor,
        string workplaceName,
        bool hasViolations,
        DateTime commissionDate,
        DateTime nextDueDate,
        string result)
    {
        return new MedicalCommissionItem
        {
            Id = Guid.NewGuid(),
            CommissionType = commissionType,
            EmployeeId = employee.Id,
            DoctorId = doctor.Id,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            EmployeeEmail = employee.Email,
            WorkplaceName = workplaceName,
            HasViolations = hasViolations,
            DoctorName = $"{doctor.FirstName} {doctor.LastName}",
            DoctorEmail = doctor.Email,
            CommissionDate = commissionDate,
            NextDueDate = nextDueDate,
            Result = result,
            Status = "Назначена",
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Копирует коллекцию MedicalCommissionItem для отчёта.
    /// </summary>
    public static IReadOnlyList<MedicalCommissionItem> ToReportList(IEnumerable<MedicalCommissionItem> items)
        => items.Select(ToReportItem).ToList();
}

/// <summary>
/// Маппер между StoreModel инвентаризации СИЗ и связанными DTO.
/// </summary>
public static class PpeInventoryMapper
{
    /// <summary>
    /// Создаёт PpeInventoryItem из параметров создания.
    /// </summary>
    public static PpeInventoryItem CreateFromRequest(
        string inventoryType,
        string department,
        EmployeeDto responsible,
        DateTime inventoryDate)
    {
        return new PpeInventoryItem
        {
            Id = Guid.NewGuid(),
            InventoryType = inventoryType,
            Department = department,
            ResponsibleEmployeeId = responsible.Id,
            ResponsibleName = $"{responsible.FirstName} {responsible.LastName}",
            ResponsibleEmail = responsible.Email,
            InventoryDate = inventoryDate,
            TotalItems = 0,
            DefectiveItems = 0,
            Conclusion = string.Empty,
            IsCompleted = false,
            CompletedAt = null,
            CompletedBy = null,
            Checklist = CreateDefaultPpeChecklist(inventoryType),
            Confirmations = new List<PpeInventoryConfirmation>()
        };
    }

    /// <summary>
    /// Создаёт стандартный чек-лист для инвентаризации СИЗ.
    /// </summary>
    public static List<PpeInventoryChecklistItem> CreateDefaultPpeChecklist(string inventoryType)
    {
        return inventoryType switch
        {
            "Плановая" => new List<PpeInventoryChecklistItem>
            {
                new() { Name = "Подготовка ведомости СИЗ", IsDone = false },
                new() { Name = "Осмотр СИЗ на рабочих местах", IsDone = false },
                new() { Name = "Проверка сроков годности", IsDone = false },
                new() { Name = "Составление акта инвентаризации", IsDone = false },
                new() { Name = "Подписание акта ответственным", IsDone = false }
            },
            "Внеплановая" => new List<PpeInventoryChecklistItem>
            {
                new() { Name = "Определение причины внеплановой проверки", IsDone = false },
                new() { Name = "Осмотр указанных СИЗ", IsDone = false },
                new() { Name = "Фиксация результатов", IsDone = false },
                new() { Name = "Подписание акта", IsDone = false }
            },
            "Годовая" => new List<PpeInventoryChecklistItem>
            {
                new() { Name = "Полная инвентаризация всех СИЗ", IsDone = false },
                new() { Name = "Сверка с учётной документацией", IsDone = false },
                new() { Name = "Выявление недостач и излишков", IsDone = false },
                new() { Name = "Проверка условий хранения", IsDone = false },
                new() { Name = "Составление годового акта", IsDone = false },
                new() { Name = "Утверждение акта руководителем", IsDone = false }
            },
            _ => new List<PpeInventoryChecklistItem>
            {
                new() { Name = "Осмотр СИЗ", IsDone = false },
                new() { Name = "Фиксация результатов", IsDone = false },
                new() { Name = "Подписание акта", IsDone = false }
            }
        };
    }

    /// <summary>
    /// Копирует PpeInventoryItem (глубокое копирование для отчёта).
    /// </summary>
    public static PpeInventoryItem DeepCopy(PpeInventoryItem source)
    {
        return new PpeInventoryItem
        {
            Id = source.Id,
            InventoryType = source.InventoryType,
            Department = source.Department,
            ResponsibleEmployeeId = source.ResponsibleEmployeeId,
            ResponsibleName = source.ResponsibleName,
            ResponsibleEmail = source.ResponsibleEmail,
            InventoryDate = source.InventoryDate,
            Conclusion = source.Conclusion,
            TotalItems = source.TotalItems,
            DefectiveItems = source.DefectiveItems,
            IsCompleted = source.IsCompleted,
            CompletedAt = source.CompletedAt,
            CompletedBy = source.CompletedBy,
            Checklist = source.Checklist.Select(c => new PpeInventoryChecklistItem { Name = c.Name, IsDone = c.IsDone }).ToList(),
            Confirmations = source.Confirmations.Select(c => new PpeInventoryConfirmation
            {
                UserName = c.UserName,
                Email = c.Email,
                ConfirmedAt = c.ConfirmedAt
            }).ToList()
        };
    }
}

/// <summary>
/// Маппер для справок (сертификатов).
/// </summary>
public static class CertificateMapper
{
    /// <summary>
    /// Создаёт CertificateItem из параметров отправки.
    /// </summary>
    public static CertificateItem CreateFromSubmission(
        string employeeUserName,
        string employeeEmail,
        string title,
        string comment,
        DateTime? expiryDate,
        string fileName,
        string contentType,
        byte[] fileContent)
    {
        return new CertificateItem
        {
            Id = Guid.NewGuid(),
            EmployeeUserName = employeeUserName,
            EmployeeEmail = employeeEmail,
            Title = title,
            Comment = comment,
            Status = "Отправлено",
            ExpiryDate = expiryDate,
            FileName = fileName,
            ContentType = contentType,
            FileContent = fileContent,
            CreatedAt = DateTime.UtcNow
        };
    }
}

/// <summary>
/// Маппер для нормативных документов.
/// </summary>
public static class DocumentMapper
{
    /// <summary>
    /// Создаёт RegulatoryDocumentItem из параметров загрузки.
    /// </summary>
    public static RegulatoryDocumentItem CreateFromUpload(
        string? title,
        string fileName,
        string contentType,
        byte[] content)
    {
        return new RegulatoryDocumentItem
        {
            Id = Guid.NewGuid(),
            Title = string.IsNullOrWhiteSpace(title) ? fileName : title,
            FileName = fileName,
            ContentType = contentType,
            Content = content,
            UploadedAt = DateTime.UtcNow
        };
    }
}

/// <summary>
/// Маппер для вопросов тестирования.
/// </summary>
public static class QuestionMapper
{
    /// <summary>
    /// Создаёт QuestionDto из параметров создания.
    /// </summary>
    public static QuestionDto CreateNew(
        string text,
        string correctAnswer,
        string? option1,
        string? option2,
        string? option3,
        string? option4)
    {
        return new QuestionDto
        {
            Id = Guid.NewGuid(),
            Text = text,
            CorrectAnswer = correctAnswer,
            Option1 = option1,
            Option2 = option2,
            Option3 = option3,
            Option4 = option4,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Обновляет QuestionDto из параметров редактирования.
    /// </summary>
    public static QuestionDto UpdateExisting(
        Guid id,
        string text,
        string correctAnswer,
        string? option1,
        string? option2,
        string? option3,
        string? option4)
    {
        return new QuestionDto
        {
            Id = id,
            Text = text,
            CorrectAnswer = correctAnswer,
            Option1 = option1,
            Option2 = option2,
            Option3 = option3,
            Option4 = option4
        };
    }
}
