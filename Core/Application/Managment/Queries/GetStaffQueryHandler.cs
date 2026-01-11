using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Managment.Queries
{
    public class GetStaffQueryHandler
    {
        private readonly IOrganizationRepository _repo;
        public GetStaffQueryHandler(IOrganizationRepository repo) => _repo = repo;
        public async Task<IEnumerable<StaffMember>> Handle(GetStaffQuery query, CancellationToken ct = default)
            => await _repo.GetStaffAsync(ct);
    }
}
