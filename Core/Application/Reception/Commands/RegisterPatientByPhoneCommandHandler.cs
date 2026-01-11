using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Reception.Commands
{
    public class RegisterPatientByPhoneCommandHandler
    {
        private readonly IReceptionRepository _repo;
        public RegisterPatientByPhoneCommandHandler(IReceptionRepository repo) => _repo = repo;
        public async Task Handle(RegisterPatientByPhoneCommand cmd, CancellationToken ct = default)
        {
            var patient = new Patient
            {
                Id = Guid.NewGuid(),
                Name = cmd.Name,
                Phone = cmd.Phone,
                Email = cmd.Email
            };
            await _repo.RegisterPatientAsync(patient, ct);
        }
    }
}
