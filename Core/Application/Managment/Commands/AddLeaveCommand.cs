namespace SDOPL.Core.Application.Managment.Commands
{
    public record AddLeaveCommand(Guid StaffMemberId, DateTime From, DateTime To, string Reason);
}
