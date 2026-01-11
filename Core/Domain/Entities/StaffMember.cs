namespace SDOPL.Core.Domain.Entities
{
    public class StaffMember
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Role { get; set; } = default!; 
        public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
        public ICollection<Leave> Leaves { get; set; } = new List<Leave>();
    }
}
