namespace SDOPL.Core.Domain.Entities
{
    public class MedicalService
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public string Description { get; set; } = default!;
    }
}
