using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Managment.Queries
{
    public class GetRoomsQueryHandler
    {
        private readonly IOrganizationRepository _repo;
        public GetRoomsQueryHandler(IOrganizationRepository repo) => _repo = repo;
        public async Task<IEnumerable<Room>> Handle(GetRoomsQuery query, CancellationToken ct = default)
            => await _repo.GetRoomsAsync(ct);
    }
}
