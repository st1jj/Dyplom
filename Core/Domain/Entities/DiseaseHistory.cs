namespace SDOPL.Core.Domain.Entities
{
    public class DiseaseHistory
    {
        public Guid Id { get; set; }
        public Guid MedicalRecordId { get; set; }
        public MedicalRecord MedicalRecord { get; set; } = default!;
        public string Disease { get; set; } = default!;
        public DateTime DiagnosedOn { get; set; }
    }
}
