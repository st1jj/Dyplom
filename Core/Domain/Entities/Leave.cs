namespace SDOPL.Core.Domain.Entities
{
    public class Leave
    {
        public Guid Id { get; set; }
        public Guid StaffMemberId { get; set; }
        public StaffMember StaffMember { get; set; } = default!;
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string Reason { get; set; } = default!;
    }
}
