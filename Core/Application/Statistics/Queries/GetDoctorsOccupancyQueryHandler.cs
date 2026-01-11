using SDOPL.Core.Domain.Abstractions;

namespace SDOPL.Core.Application.Statistics.Queries
{
    public class GetDoctorsOccupancyQueryHandler
    {
        private readonly IDoctorRepository _repo;
        public GetDoctorsOccupancyQueryHandler(IDoctorRepository repo) => _repo = repo;

        public async Task<IDictionary<string, int>> Handle(GetDoctorsOccupancyQuery query)
        {
            var calendar = await _repo.GetDoctorCalendarAsync(query.Date);
            return calendar
                .GroupBy(e => e.Doctor.Name)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
