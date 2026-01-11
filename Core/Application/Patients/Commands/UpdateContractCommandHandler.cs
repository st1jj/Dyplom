using SDOPL.Core.Domain.Abstractions;

namespace SDOPL.Core.Application.Patients.Commands
{
    public class UpdateContactCommandHandler
    {
        private readonly IPatientRepository _repository;
        public UpdateContactCommandHandler(IPatientRepository repository) => _repository = repository;

        public async Task Handle(UpdateContactCommand command, string userId, CancellationToken cancellationToken = default)
        {
            await _repository.UpdateContactAsync(userId, command.Email, command.Phone, cancellationToken);
        }
    }
}
