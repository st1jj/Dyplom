using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SDOPL.Core.Application.Visits.Commands;
using SDOPL.Core.Application.Visits.Queries;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitsController : ControllerBase
    {
        private readonly RegisterVisitCommandHandler _registerHandler;
        private readonly GetVisitsQueryHandler _getHandler;

        public VisitsController(RegisterVisitCommandHandler registerHandler, GetVisitsQueryHandler getHandler)
        {
            _registerHandler = registerHandler;
            _getHandler = getHandler;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] RegisterVisitCommand command)
        {
            await _registerHandler.Handle(command);
            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Visit>>> Get()
        {
            var visits = await _getHandler.Handle(new GetVisitsQuery());
            return Ok(visits);
        }
    }
}
