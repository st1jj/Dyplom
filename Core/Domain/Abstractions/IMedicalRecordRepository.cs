using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Domain.Abstractions
{
    public interface IMedicalRecordRepository
    {
        Task<MedicalRecord?> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
        Task AddAsync(MedicalRecord record, CancellationToken cancellationToken = default);
        Task AddScanAsync(MedicalScan scan, CancellationToken cancellationToken = default);
        Task AddDocumentAsync(ElectronicDocument doc, CancellationToken cancellationToken = default);
        Task<IEnumerable<DiseaseHistory>> GetDiseaseHistoryAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
    }
}
