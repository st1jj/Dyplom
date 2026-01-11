using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.MedicalRecords.Queries
{
    public class GetMedicalRecordQueryHandler
    {
        private readonly IMedicalRecordRepository _repository;
        public GetMedicalRecordQueryHandler(IMedicalRecordRepository repository) => _repository = repository;

        public async Task<MedicalRecord?> Handle(GetMedicalRecordQuery query, CancellationToken cancellationToken = default)
        {
            return await _repository.GetByPatientIdAsync(query.PatientId, cancellationToken);
        }
    }
}
