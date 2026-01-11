namespace SDOPL.Core.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = default!;
        public Guid ServiceId { get; set; }
        public MedicalService Service { get; set; } = default!;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Method { get; set; } = default!; // "Online", "Na miejscu"
        public bool IsPaid { get; set; }
        public string TransactionId { get; set; } = default!; // z Stripe/PayU/Przelewy24
    }
}
