using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Patients.Commands
{
    public class RegisterPatientCommandHandler
    {
        private readonly IPatientRepository _repository;
        public RegisterPatientCommandHandler(IPatientRepository repository) => _repository = repository;

        public async Task Handle(RegisterPatientCommand command, string userId, CancellationToken cancellationToken = default)
        {
            var patient = new Patient
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Name = command.Name,
                Email = command.Email,
                Phone = command.Phone
            };
            await _repository.AddAsync(patient, cancellationToken);
        }
    }
}
