using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Doctors.Queries
{
    public class GetDoctorCalendarQueryHandler
    {
        private readonly IDoctorRepository _repo;
        public GetDoctorCalendarQueryHandler(IDoctorRepository repo) => _repo = repo;
        public async Task<IEnumerable<Visit>> Handle(GetDoctorCalendarQuery query, CancellationToken ct = default)
        {
            var doctor = await _repo.GetByUserIdAsync(query.UserId, ct);
            if (doctor == null) return Enumerable.Empty<Visit>();
            return await _repo.GetVisitsAsync(doctor.Id, query.From, query.To, ct);
        }
    }
}
