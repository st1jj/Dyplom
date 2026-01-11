namespace SDOPL.Core.Domain.Entities
{
    public class Shift
    {
        public Guid Id { get; set; }
        public Guid StaffMemberId { get; set; }
        public StaffMember StaffMember { get; set; } = default!;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public Guid? RoomId { get; set; }
        public Room? Room { get; set; }
    }
}
