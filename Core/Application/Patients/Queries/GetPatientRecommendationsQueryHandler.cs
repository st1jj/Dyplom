using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Patients.Queries
{
    public class GetPatientRecommendationsQueryHandler
    {
        private readonly IPatientRepository _repository;
        public GetPatientRecommendationsQueryHandler(IPatientRepository repository) => _repository = repository;

        public async Task<IEnumerable<Recommendation>> Handle(GetPatientRecommendationsQuery query, CancellationToken cancellationToken = default)
        {
            var patient = await _repository.GetByUserIdAsync(query.UserId, cancellationToken);
            return patient?.Recommendations ?? Enumerable.Empty<Recommendation>();
        }
    }
}
