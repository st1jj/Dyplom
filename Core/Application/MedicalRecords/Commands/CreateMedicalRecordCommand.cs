namespace SDOPL.Core.Application.MedicalRecords.Commands
{
    
        public record CreateMedicalRecordCommand(Guid PatientId, string Interview, string Examination, string Diagnosis);
    
}
