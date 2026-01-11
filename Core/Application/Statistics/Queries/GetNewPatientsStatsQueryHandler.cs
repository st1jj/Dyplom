using SDOPL.Core.Domain.Abstractions;

namespace SDOPL.Core.Application.Statistics.Queries
{
    public class GetNewPatientsStatsQueryHandler
    {
        private readonly IPatientRepository _repo;
        public GetNewPatientsStatsQueryHandler(IPatientRepository repo) => _repo = repo;

        public async Task<int> Handle(GetNewPatientsStatsQuery query)
        {
            var patients = await _repo.GetPatientsRegisteredAsync(query.From, query.To);
            return patients.Count();
        }
    }
}
