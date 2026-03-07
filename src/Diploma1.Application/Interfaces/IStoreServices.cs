using Diploma1.Application.StoreModels;

namespace Diploma1.Application.Interfaces;

public interface IBriefingStoreService
{
    IReadOnlyList<BriefingItem> GetAll();
    void Add(BriefingItem item);
    bool Delete(Guid id);
    bool Complete(Guid id, string? completedBy = null);
    bool UpdateChecklist(Guid id, IReadOnlyList<bool> states);
    bool ConfirmParticipation(Guid id, string userName, string email);
}

public interface ICertificateStoreService
{
    IReadOnlyList<CertificateItem> GetAll();
    void Add(CertificateItem item);
    bool SetStatus(Guid id, string status);
    bool Delete(Guid id);
}

public interface IDocumentStoreService
{
    IReadOnlyList<RegulatoryDocumentItem> GetAll();
    RegulatoryDocumentItem? Get(Guid id);
    void Add(RegulatoryDocumentItem item);
    bool Delete(Guid id);
}

public interface ITestResultStoreService
{
    void Add(TestResultItem item);
    IReadOnlyList<TestResultItem> GetAll();
    TestResultItem? GetLatestForEmployee(Guid employeeId);
}

public interface IMedicalCommissionStoreService
{
    IReadOnlyList<MedicalCommissionItem> GetAll();
    MedicalCommissionItem? GetById(Guid id);
    void AddOrUpdate(MedicalCommissionItem item);
    bool Delete(Guid id);
    bool Conduct(Guid id, DateTime conductedAt, string result, string? conclusion);
}

public interface IPpeInventoryStoreService
{
    IReadOnlyList<PpeInventoryItem> GetAll();
    void Add(PpeInventoryItem item);
    bool Delete(Guid id);
    bool Complete(Guid id, string? completedBy = null);
    bool UpdateChecklist(Guid id, IReadOnlyList<bool> states);
    bool UpdateExecutionData(Guid id, int totalItems, int defectiveItems, string conclusion);
    bool ConfirmParticipation(Guid id, string userName, string email);
}
