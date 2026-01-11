namespace SDOPL.Core.Domain.Entities
{
    public class Allergy
    {
        public Guid Id { get; set; }
        public Guid MedicalRecordId { get; set; }
        public MedicalRecord MedicalRecord { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Reaction { get; set; } = default!;
    }
}
