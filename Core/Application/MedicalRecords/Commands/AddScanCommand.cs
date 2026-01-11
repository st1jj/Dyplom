namespace SDOPL.Core.Application.MedicalRecords.Commands
{
    public record AddScanCommand(Guid MedicalRecordId, string FileName, byte[] Data);
}
