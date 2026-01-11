using Microsoft.EntityFrameworkCore;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Infrastructure.Persistence
{
    public class VisitRepository : IVisitRepository
    {
        private readonly SDOPLDbContext _context;

        public VisitRepository(SDOPLDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Visit visit, CancellationToken cancellationToken = default)
        {
            _context.Visits.Add(visit);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Visit>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Visits
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Visit?> GetByIdAsync(Guid visitId, CancellationToken cancellationToken = default)
        {
            return await _context.Visits
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == visitId, cancellationToken);
        }

        public async Task<IEnumerable<Visit>> GetVisitsAsync(
            DateTime from,
            DateTime to,
            CancellationToken cancellationToken = default)
        {
            return await _context.Visits
                .Where(v => v.Date >= from && v.Date <= to)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task UpdateAsync(Visit visit, CancellationToken cancellationToken = default)
        {
            _context.Visits.Update(visit);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
