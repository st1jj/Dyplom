namespace SDOPL.Core.Domain.Entities
{
    public class Visit
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public Patient Patient { get; set; } = default!;
        public Guid DoctorId { get; set; }
        public Doctor Doctor { get; set; } = default!;
        public DateTime Date { get; set; }
        public string Description { get; set; } = default!;
        public ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();
        public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
        public string PatientName { get; internal set; }
    }
}
