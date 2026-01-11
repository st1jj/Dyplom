using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Doctors.Commands
{
    public class AddRecommendationCommandHandler
    {
        private readonly IVisitRepository _repo;
        public AddRecommendationCommandHandler(IVisitRepository repo) => _repo = repo;
        public async Task Handle(AddRecommendationCommand cmd, CancellationToken ct = default)
        {
            var visit = await _repo.GetByIdAsync(cmd.VisitId, ct) as Visit;
            if (visit == null) return;
            visit.Recommendations.Add(new Recommendation { Id = Guid.NewGuid(), VisitId = cmd.VisitId, Content = cmd.Content, Date = DateTime.UtcNow });
            await _repo.UpdateAsync(visit, ct);
        }
    }
}
