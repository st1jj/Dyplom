using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Patients.Queries
{
    public class GetChildrenQueryHandler
    {
        private readonly IPatientRepository _repository;
        public GetChildrenQueryHandler(IPatientRepository repository) => _repository = repository;

        public async Task<IEnumerable<Patient>> Handle(GetChildrenQuery query, CancellationToken cancellationToken = default)
        {
            var patient = await _repository.GetByUserIdAsync(query.UserId, cancellationToken);
            return patient?.Children ?? Enumerable.Empty<Patient>();
        }
    }
}
