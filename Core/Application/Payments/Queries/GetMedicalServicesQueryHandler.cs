using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Payments.Queries
{
    public class GetMedicalServicesQueryHandler
    {
        private readonly IPaymentRepository _repo;
        public GetMedicalServicesQueryHandler(IPaymentRepository repo) => _repo = repo;
        public async Task<IEnumerable<MedicalService>> Handle(GetMedicalServicesQuery query, CancellationToken ct = default)
            => await _repo.GetServicesAsync(ct);
    }
}
