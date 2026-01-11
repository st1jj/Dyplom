using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Visits.Queries
{
    public class GetVisitsQueryHandler
    {
        private readonly IVisitRepository _repository;

        public GetVisitsQueryHandler(IVisitRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Visit>> Handle(GetVisitsQuery query, CancellationToken cancellationToken = default)
        {
            return await _repository.GetAllAsync(cancellationToken);
        }
    }
}
