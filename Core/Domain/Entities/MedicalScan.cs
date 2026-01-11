namespace SDOPL.Core.Domain.Entities
{
    public class MedicalScan
    {
        public Guid Id { get; set; }
        public Guid MedicalRecordId { get; set; }
        public MedicalRecord MedicalRecord { get; set; } = default!;
        public string FileName { get; set; } = default!;
        public byte[] Data { get; set; } = default!;
        public DateTime Date { get; set; }
    }
}
