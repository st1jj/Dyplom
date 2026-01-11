namespace SDOPL.Core.Domain.Entities
{
    public class Invoice
    {
        internal object PatientName;
        internal object Amount;

        public Guid Id { get; set; }
        public Guid PaymentId { get; set; }
        public Payment Payment { get; set; } = default!;
        public string Number { get; set; } = default!;
        public DateTime IssuedAt { get; set; }
        public string Type { get; set; } = default!;
        public DateTime Date { get; internal set; }
        public string PatientAddress { get; internal set; }
        public string? Description { get; internal set; }
    }
}
