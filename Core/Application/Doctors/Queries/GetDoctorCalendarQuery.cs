namespace SDOPL.Core.Application.Doctors.Queries
{
    public record GetDoctorCalendarQuery(string UserId, DateTime? From = null, DateTime? To = null);
}
