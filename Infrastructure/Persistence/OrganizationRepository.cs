using Microsoft.EntityFrameworkCore;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Infrastructure.Persistence
{
    public class OrganizationRepository : IOrganizationRepository
    {
        private readonly SDOPLDbContext _context;
        public OrganizationRepository(SDOPLDbContext context) => _context = context;

        public async Task<IEnumerable<StaffMember>> GetStaffAsync(CancellationToken cancellationToken = default)
            => await _context.StaffMembers.Include(s => s.Shifts).Include(s => s.Leaves).ToListAsync(cancellationToken);

        public async Task AddShiftAsync(Shift shift, CancellationToken cancellationToken = default)
        {
            _context.Shifts.Add(shift);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Shift>> GetShiftsAsync(DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Shifts.Include(s => s.StaffMember).Include(s => s.Room).AsQueryable();
            if (from.HasValue) query = query.Where(s => s.Start >= from.Value);
            if (to.HasValue) query = query.Where(s => s.End <= to.Value);
            return await query.ToListAsync(cancellationToken);
        }

        public async Task AddLeaveAsync(Leave leave, CancellationToken cancellationToken = default)
        {
            _context.Leaves.Add(leave);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Leave>> GetLeavesAsync(Guid staffId, CancellationToken cancellationToken = default)
            => await _context.Leaves.Where(l => l.StaffMemberId == staffId).ToListAsync(cancellationToken);

        public async Task<IEnumerable<Room>> GetRoomsAsync(CancellationToken cancellationToken = default)
            => await _context.Rooms.Include(r => r.Shifts).ToListAsync(cancellationToken);

        public async Task<IEnumerable<Shift>> GetRoomScheduleAsync(Guid roomId, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Shifts.Include(s => s.StaffMember).Where(s => s.RoomId == roomId);
            if (from.HasValue) query = query.Where(s => s.Start >= from.Value);
            if (to.HasValue) query = query.Where(s => s.End <= to.Value);
            return await query.ToListAsync(cancellationToken);
        }
    }
}
