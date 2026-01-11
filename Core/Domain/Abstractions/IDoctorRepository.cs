using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Domain.Abstractions
{
    public interface IDoctorRepository
    {
        Task<Doctor?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Visit>> GetVisitsAsync(Guid doctorId, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default);
        Task AddQuickNoteAsync(QuickNote note, CancellationToken cancellationToken = default);
        Task<IEnumerable<QuickNote>> GetQuickNotesAsync(Guid doctorId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Visit>> GetDoctorCalendarAsync(DateTime date);
        Task AddAsync(Doctor doctor);
    }
}
