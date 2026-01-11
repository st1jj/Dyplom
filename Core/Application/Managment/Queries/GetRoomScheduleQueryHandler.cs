using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Managment.Queries
{
    public class GetRoomScheduleQueryHandler
    {
        private readonly IOrganizationRepository _repo;
        public GetRoomScheduleQueryHandler(IOrganizationRepository repo) => _repo = repo;
        public async Task<IEnumerable<Shift>> Handle(GetRoomScheduleQuery query, CancellationToken ct = default)
            => await _repo.GetRoomScheduleAsync(query.RoomId, query.From, query.To, ct);
    }
}
