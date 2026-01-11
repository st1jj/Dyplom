using SDOPL.Core.Domain.Abstractions;

namespace SDOPL.Core.Application.Statistics.Queries
{
    public class GetVisitsStatsQueryHandler
    {
        private readonly IVisitRepository _repo;
        public GetVisitsStatsQueryHandler(IVisitRepository repo) => _repo = repo;

        public async Task<IDictionary<DateTime, int>> Handle(GetVisitsStatsQuery query)
        {
            var visits = await _repo.GetVisitsAsync(query.From, query.To);
            return visits
                .GroupBy(v => v.Date.Date)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
