using Microsoft.EntityFrameworkCore;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Infrastructure.Persistence
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly SDOPLDbContext _context;
        public DoctorRepository(SDOPLDbContext context) => _context = context;

        public async Task<Doctor?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
            => await _context.Doctors
                .Include(d => d.Visits)
                .FirstOrDefaultAsync(d => d.UserId == userId, cancellationToken);

        public async Task<IEnumerable<Visit>> GetVisitsAsync(Guid doctorId, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Visits
                .Include(v => v.Patient)
                .Where(v => v.DoctorId == doctorId);

            if (from.HasValue) query = query.Where(v => v.Date >= from.Value);
            if (to.HasValue) query = query.Where(v => v.Date <= to.Value);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task AddQuickNoteAsync(QuickNote note, CancellationToken cancellationToken = default)
        {
            _context.QuickNotes.Add(note);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<QuickNote>> GetQuickNotesAsync(Guid doctorId, CancellationToken cancellationToken = default)
            => await _context.QuickNotes
                .Where(q => q.DoctorId == doctorId)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync(cancellationToken);

        public async Task<IEnumerable<Visit>> GetDoctorCalendarAsync(DateTime date)
        {
            return await _context.Visits
                .Include(v => v.Doctor)
                .Include(v => v.Patient)
                .Where(v => v.Date.Date == date.Date)
                .ToListAsync();
        }
        public async Task AddAsync(Doctor doctor)
        {
            await _context.Doctors.AddAsync(doctor);
            await _context.SaveChangesAsync();
        }
    }
}
