using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Managment.Queries
{
    public class GetShiftsQueryHandler
    {
        private readonly IOrganizationRepository _repo;
        public GetShiftsQueryHandler(IOrganizationRepository repo) => _repo = repo;
        public async Task<IEnumerable<Shift>> Handle(GetShiftsQuery query, CancellationToken ct = default)
            => await _repo.GetShiftsAsync(query.From, query.To, ct);
    }
}
