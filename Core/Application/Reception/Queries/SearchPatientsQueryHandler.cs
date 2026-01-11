using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Reception.Queries
{
    public class SearchPatientsQueryHandler
    {
        private readonly IReceptionRepository _repo;
        public SearchPatientsQueryHandler(IReceptionRepository repo) => _repo = repo;
        public async Task<IEnumerable<Patient>> Handle(SearchPatientsQuery query, CancellationToken ct = default)
            => await _repo.SearchPatientsAsync(query.Query, ct);
    }
}