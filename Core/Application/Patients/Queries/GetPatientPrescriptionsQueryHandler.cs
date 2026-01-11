using Microsoft.AspNetCore.Mvc;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Patients.Queries
{
    public class GetPatientPrescriptionsQueryHandler
    {
        private readonly IPatientRepository _repository;
        public GetPatientPrescriptionsQueryHandler(IPatientRepository repository) => _repository = repository;

        public async Task<IEnumerable<Prescription>> Handle(GetPatientPrescriptionsQuery query, CancellationToken cancellationToken = default)
        {
            var patient = await _repository.GetByUserIdAsync(query.UserId, cancellationToken);
            return patient?.Prescriptions ?? Enumerable.Empty<Prescription>();
        }
    }
}
