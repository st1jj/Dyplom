using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SDOPL.Core.Application.Managment.Commands;
using SDOPL.Core.Application.Managment.Queries;

namespace SDOPL.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrganizationController : ControllerBase
    {
        private readonly GetStaffQueryHandler _staffHandler;
        private readonly AddShiftCommandHandler _addShiftHandler;
        private readonly AddLeaveCommandHandler _addLeaveHandler;
        private readonly GetShiftsQueryHandler _shiftsHandler;
        private readonly GetRoomsQueryHandler _roomsHandler;
        private readonly GetRoomScheduleQueryHandler _roomScheduleHandler;

        public OrganizationController(
            GetStaffQueryHandler staffHandler,
            AddShiftCommandHandler addShiftHandler,
            AddLeaveCommandHandler addLeaveHandler,
            GetShiftsQueryHandler shiftsHandler,
            GetRoomsQueryHandler roomsHandler,
            GetRoomScheduleQueryHandler roomScheduleHandler)
        {
            _staffHandler = staffHandler;
            _addShiftHandler = addShiftHandler;
            _addLeaveHandler = addLeaveHandler;
            _shiftsHandler = shiftsHandler;
            _roomsHandler = roomsHandler;
            _roomScheduleHandler = roomScheduleHandler;
        }

        [HttpGet("staff")]
        public async Task<IActionResult> GetStaff()
        {
            var staff = await _staffHandler.Handle(new GetStaffQuery());
            return Ok(staff);
        }

        [HttpPost("shift")]
        public async Task<IActionResult> AddShift([FromBody] AddShiftCommand command)
        {
            await _addShiftHandler.Handle(command);
            return Ok();
        }

        [HttpPost("leave")]
        public async Task<IActionResult> AddLeave([FromBody] AddLeaveCommand command)
        {
            await _addLeaveHandler.Handle(command);
            return Ok();
        }

        [HttpGet("shifts")]
        public async Task<IActionResult> GetShifts([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var shifts = await _shiftsHandler.Handle(new GetShiftsQuery(from, to));
            return Ok(shifts);
        }

        [HttpGet("rooms")]
        public async Task<IActionResult> GetRooms()
        {
            var rooms = await _roomsHandler.Handle(new GetRoomsQuery());
            return Ok(rooms);
        }

        [HttpGet("room-schedule/{roomId}")]
        public async Task<IActionResult> GetRoomSchedule(Guid roomId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var schedule = await _roomScheduleHandler.Handle(new GetRoomScheduleQuery(roomId, from, to));
            return Ok(schedule);
        }
    }
}
