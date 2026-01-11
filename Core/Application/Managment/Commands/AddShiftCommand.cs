namespace SDOPL.Core.Application.Managment.Commands
{
    public record AddShiftCommand(Guid StaffMemberId, DateTime Start, DateTime End, Guid? RoomId);
}
