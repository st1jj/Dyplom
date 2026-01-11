using SDOPL.Core.Domain.Abstractions;

namespace SDOPL.Core.Application.Statistics.Queries
{
    public class GetCommonDiseasesStatsQueryHandler
    {
        private readonly IMedicalRecordRepository _repo;
        public GetCommonDiseasesStatsQueryHandler(IMedicalRecordRepository repo) => _repo = repo;

        public async Task<IDictionary<string, int>> Handle(GetCommonDiseasesStatsQuery query)
        {
            var records = await _repo.GetDiseaseHistoryAsync(query.From, query.To);
            return records
                .GroupBy(d => d.Disease)
                .OrderByDescending(g => g.Count())
                .Take(10)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
