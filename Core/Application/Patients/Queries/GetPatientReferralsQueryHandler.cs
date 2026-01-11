using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Patients.Queries
{
    public class GetPatientReferralsQueryHandler
    {
        private readonly IPatientRepository _repository;
        public GetPatientReferralsQueryHandler(IPatientRepository repository) => _repository = repository;

        public async Task<IEnumerable<Referral>> Handle(GetPatientReferralsQuery query, CancellationToken cancellationToken = default)
        {
            var patient = await _repository.GetByUserIdAsync(query.UserId, cancellationToken);
            return patient?.Referrals ?? Enumerable.Empty<Referral>();
        }
    }
}
