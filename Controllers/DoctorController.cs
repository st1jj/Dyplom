using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SDOPL.Core.Application.Doctors.Commands;
using SDOPL.Core.Application.Doctors.Queries;
using System.Security.Claims;

namespace SDOPL.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly GetDoctorCalendarQueryHandler _calendarHandler;
        private readonly GetPatientCardQueryHandler _patientCardHandler;
        private readonly AddRecommendationCommandHandler _recommendationHandler;
        private readonly AddQuickNoteCommandHandler _quickNoteHandler;

        public DoctorController(
            GetDoctorCalendarQueryHandler calendarHandler,
            GetPatientCardQueryHandler patientCardHandler,
            AddRecommendationCommandHandler recommendationHandler,
            AddQuickNoteCommandHandler quickNoteHandler)
        {
            _calendarHandler = calendarHandler;
            _patientCardHandler = patientCardHandler;
            _recommendationHandler = recommendationHandler;
            _quickNoteHandler = quickNoteHandler;
        }

        [HttpGet("calendar")]
        public async Task<IActionResult> GetCalendar([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var visits = await _calendarHandler.Handle(new GetDoctorCalendarQuery(userId, from, to));
            return Ok(visits);
        }

        [HttpGet("patient/{patientId}")]
        public async Task<IActionResult> GetPatientCard(Guid patientId)
        {
            var card = await _patientCardHandler.Handle(new GetPatientCardQuery(patientId));
            return Ok(card);
        }

        [HttpPost("visit/{visitId}/recommendation")]
        public async Task<IActionResult> AddRecommendation(Guid visitId, [FromBody] string content)
        {
            await _recommendationHandler.Handle(new AddRecommendationCommand(visitId, content));
            return Ok();
        }

        [HttpPost("quicknote")]
        public async Task<IActionResult> AddQuickNote([FromBody] string content)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _quickNoteHandler.Handle(new AddQuickNoteCommand(userId, content));
            return Ok();
        }
    }
}
