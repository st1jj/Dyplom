namespace SDOPL.Core.Domain.Entities
{
    public class ElectronicDocument
    {
        public Guid Id { get; set; }
        public Guid MedicalRecordId { get; set; }
        public MedicalRecord MedicalRecord { get; set; } = default!;
        public string Type { get; set; } = default!; // e-Recepta, e-Skierowanie, e-Zwolnienie
        public string Content { get; set; } = default!;
        public DateTime Date { get; set; }
    }
}
