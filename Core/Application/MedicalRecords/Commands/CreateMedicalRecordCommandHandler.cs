using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.MedicalRecords.Commands
{
    public class CreateMedicalRecordCommandHandler
    {
        private readonly IMedicalRecordRepository _repository;
        public CreateMedicalRecordCommandHandler(IMedicalRecordRepository repository) => _repository = repository;

        public async Task Handle(CreateMedicalRecordCommand command, CancellationToken cancellationToken = default)
        {
            var record = new MedicalRecord
            {
                Id = Guid.NewGuid(),
                PatientId = command.PatientId,
                Interview = command.Interview,
                Examination = command.Examination,
                Diagnosis = command.Diagnosis
            };
            await _repository.AddAsync(record, cancellationToken);
        }
    }
}
