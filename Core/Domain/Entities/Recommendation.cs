namespace SDOPL.Core.Domain.Entities
{
    public class Recommendation
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = default!;
        public DateTime Date { get; set; }
        public string Details { get; set; } = default!;
        public Guid VisitId { get; internal set; }
        public string Content { get; internal set; }
    }
}
