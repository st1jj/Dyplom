using Microsoft.AspNetCore.Mvc;
using SDOPL.Core.Application.Statistics.Queries;

namespace SDOPL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminStatsController : ControllerBase
    {
        private readonly GetVisitsStatsQueryHandler _visitsHandler;
        private readonly GetDoctorsOccupancyQueryHandler _occupancyHandler;
        private readonly GetCommonDiseasesStatsQueryHandler _diseasesHandler;
        private readonly GetMonthlyRevenueQueryHandler _revenueHandler;
        private readonly GetNewPatientsStatsQueryHandler _patientsHandler;

        public AdminStatsController(
            GetVisitsStatsQueryHandler visitsHandler,
            GetDoctorsOccupancyQueryHandler occupancyHandler,
            GetCommonDiseasesStatsQueryHandler diseasesHandler,
            GetMonthlyRevenueQueryHandler revenueHandler,
            GetNewPatientsStatsQueryHandler patientsHandler)
        {
            _visitsHandler = visitsHandler;
            _occupancyHandler = occupancyHandler;
            _diseasesHandler = diseasesHandler;
            _revenueHandler = revenueHandler;
            _patientsHandler = patientsHandler;
        }

        [HttpGet("visits")]
        public async Task<IActionResult> GetVisitsStats([FromQuery] DateTime from, [FromQuery] DateTime to)
            => Ok(await _visitsHandler.Handle(new GetVisitsStatsQuery { From = from, To = to }));

        [HttpGet("doctors-occupancy")]
        public async Task<IActionResult> GetDoctorsOccupancy([FromQuery] DateTime date)
            => Ok(await _occupancyHandler.Handle(new GetDoctorsOccupancyQuery { Date = date }));

        [HttpGet("common-diseases")]
        public async Task<IActionResult> GetCommonDiseases([FromQuery] DateTime from, [FromQuery] DateTime to)
            => Ok(await _diseasesHandler.Handle(new GetCommonDiseasesStatsQuery { From = from, To = to }));

        [HttpGet("monthly-revenue")]
        public async Task<IActionResult> GetMonthlyRevenue([FromQuery] DateTime year)
            => Ok(await _revenueHandler.Handle(new GetMonthlyRevenueQuery { Year = year }));

        [HttpGet("new-patients")]
        public async Task<IActionResult> GetNewPatients([FromQuery] DateTime from, [FromQuery] DateTime to)
            => Ok(await _patientsHandler.Handle(new GetNewPatientsStatsQuery { From = from, To = to }));
    }
}
