using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Patients.Queries
{
    public class GetPatientHistoryQueryHandler
    {
        private readonly IPatientRepository _repository;
        public GetPatientHistoryQueryHandler(IPatientRepository repository) => _repository = repository;

        public async Task<IEnumerable<Visit>> Handle(GetPatientHistoryQuery query, CancellationToken cancellationToken = default)
        {
            var patient = await _repository.GetByUserIdAsync(query.UserId, cancellationToken);
            return patient?.Visits ?? Enumerable.Empty<Visit>();
        }
    }
}
