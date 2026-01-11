using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.MedicalRecords.Commands
{
    public class AddDocumentCommandHandler
    {
        private readonly IMedicalRecordRepository _repository;
        public AddDocumentCommandHandler(IMedicalRecordRepository repository) => _repository = repository;

        public async Task Handle(AddDocumentCommand command, CancellationToken cancellationToken = default)
        {
            var doc = new ElectronicDocument
            {
                Id = Guid.NewGuid(),
                MedicalRecordId = command.MedicalRecordId,
                Type = command.Type,
                Content = command.Content,
                Date = DateTime.UtcNow
            };
            await _repository.AddDocumentAsync(doc, cancellationToken);
        }
    }
}
