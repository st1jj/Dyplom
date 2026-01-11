namespace SDOPL.Core.Application.Doctors.Commands
{
    public record AddRecommendationCommand(Guid VisitId, string Content);
}
