namespace SDOPL.Core.Domain.Entities
{
    public class Room
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
    }
}
