using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Domain.Abstractions
{
    public interface IOrganizationRepository
    {
        Task<IEnumerable<StaffMember>> GetStaffAsync(CancellationToken cancellationToken = default);
        Task AddShiftAsync(Shift shift, CancellationToken cancellationToken = default);
        Task<IEnumerable<Shift>> GetShiftsAsync(DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default);
        Task AddLeaveAsync(Leave leave, CancellationToken cancellationToken = default);
        Task<IEnumerable<Leave>> GetLeavesAsync(Guid staffId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Room>> GetRoomsAsync(CancellationToken cancellationToken = default);
        Task<IEnumerable<Shift>> GetRoomScheduleAsync(Guid roomId, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default);
    }
}
