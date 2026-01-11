using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Domain.Abstractions
{
    public interface IVisitRepository
    {
        Task AddAsync(Visit visit, CancellationToken cancellationToken = default);

        Task<IEnumerable<Visit>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Visit?> GetByIdAsync(Guid visitId, CancellationToken cancellationToken = default);

        Task<IEnumerable<Visit>> GetVisitsAsync(
            DateTime from,
            DateTime to,
            CancellationToken cancellationToken = default);

        Task UpdateAsync(Visit visit, CancellationToken cancellationToken = default);
    }
}
