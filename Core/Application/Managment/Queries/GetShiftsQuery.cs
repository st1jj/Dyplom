namespace SDOPL.Core.Application.Managment.Queries
{
    public record GetShiftsQuery(DateTime? From = null, DateTime? To = null);
}
