namespace SDOPL.Core.Domain.Entities
{
    public class Doctor
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public ICollection<Visit> Visits { get; set; } = new List<Visit>();
        public ICollection<QuickNote> QuickNotes { get; set; } = new List<QuickNote>();
    }
}
