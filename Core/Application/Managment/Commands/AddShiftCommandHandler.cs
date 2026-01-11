using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Managment.Commands
{
    public class AddShiftCommandHandler
    {
        private readonly IOrganizationRepository _repo;
        public AddShiftCommandHandler(IOrganizationRepository repo) => _repo = repo;
        public async Task Handle(AddShiftCommand cmd, CancellationToken ct = default)
        {
            var shift = new Shift
            {
                Id = Guid.NewGuid(),
                StaffMemberId = cmd.StaffMemberId,
                Start = cmd.Start,
                End = cmd.End,
                RoomId = cmd.RoomId
            };
            await _repo.AddShiftAsync(shift, ct);
        }
    }
}
