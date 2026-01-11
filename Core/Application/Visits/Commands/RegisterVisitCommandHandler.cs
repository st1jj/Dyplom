using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Visits.Commands
{
    public class RegisterVisitCommandHandler
    {
        private readonly IVisitRepository _repository;

        public RegisterVisitCommandHandler(IVisitRepository repository)
        {
            _repository = repository;
        }

        public async Task Handle(RegisterVisitCommand command, CancellationToken cancellationToken = default)
        {
            var visit = new Visit
            {
                Id = Guid.NewGuid(),
                PatientName = command.PatientName,
                Date = command.Date,
                Description = command.Description
            };
            await _repository.AddAsync(visit, cancellationToken);
        }
    }
}
