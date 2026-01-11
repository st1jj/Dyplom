namespace SDOPL.Core.Domain.Entities
{
    public class MedicationHistory
    {
        public Guid Id { get; set; }
        public Guid MedicalRecordId { get; set; }
        public MedicalRecord MedicalRecord { get; set; } = default!;
        public string Medication { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
