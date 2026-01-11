using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.MedicalRecords.Commands
{
    public class AddScanCommandHandler
    {
        private readonly IMedicalRecordRepository _repository;
        public AddScanCommandHandler(IMedicalRecordRepository repository) => _repository = repository;

        public async Task Handle(AddScanCommand command, CancellationToken cancellationToken = default)
        {
            var scan = new MedicalScan
            {
                Id = Guid.NewGuid(),
                MedicalRecordId = command.MedicalRecordId,
                FileName = command.FileName,
                Data = command.Data,
                Date = DateTime.UtcNow
            };
            await _repository.AddScanAsync(scan, cancellationToken);
        }
    }
}
