using SDOPL.Core.Domain.Abstractions;

namespace SDOPL.Core.Application.Reception.Queries
{
    public class GetDailyAdmissionsReportQueryHandler
    {
        private readonly IReceptionRepository _repo;
        public GetDailyAdmissionsReportQueryHandler(IReceptionRepository repo) => _repo = repo;
        public async Task<int> Handle(GetDailyAdmissionsReportQuery query, CancellationToken ct = default)
            => await _repo.GetDailyAdmissionsAsync(query.Date, ct);
    }
}
