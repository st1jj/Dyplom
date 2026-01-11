namespace SDOPL.Core.Application.Visits.Commands
{
    public record RegisterVisitCommand(string PatientName, DateTime Date, string Description);
}
