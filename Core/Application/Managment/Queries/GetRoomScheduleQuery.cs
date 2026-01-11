namespace SDOPL.Core.Application.Managment.Queries
{
    public record GetRoomScheduleQuery(Guid RoomId, DateTime? From = null, DateTime? To = null);
}
