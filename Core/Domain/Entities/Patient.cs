namespace SDOPL.Core.Domain.Entities
{
    public class Patient
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;

        public DateTime RegisteredAt { get; set; }  

        public ICollection<Visit> Visits { get; set; } = new List<Visit>();
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public ICollection<Referral> Referrals { get; set; } = new List<Referral>();
        public ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();

        public ICollection<Patient> Children { get; set; } = new List<Patient>();
        public Guid? ParentId { get; set; }
        public Patient? Parent { get; set; }
    }
}
