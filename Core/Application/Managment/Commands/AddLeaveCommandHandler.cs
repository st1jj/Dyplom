using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Managment.Commands
{
    public class AddLeaveCommandHandler
    {
        private readonly IOrganizationRepository _repo;
        public AddLeaveCommandHandler(IOrganizationRepository repo) => _repo = repo;
        public async Task Handle(AddLeaveCommand cmd, CancellationToken ct = default)
        {
            var leave = new Leave
            {
                Id = Guid.NewGuid(),
                StaffMemberId = cmd.StaffMemberId,
                From = cmd.From,
                To = cmd.To,
                Reason = cmd.Reason
            };
            await _repo.AddLeaveAsync(leave, ct);
        }
    }
}
