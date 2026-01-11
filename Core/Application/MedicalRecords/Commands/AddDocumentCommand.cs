namespace SDOPL.Core.Application.MedicalRecords.Commands
{
    public record AddDocumentCommand(Guid MedicalRecordId, string Type, string Content);
}
