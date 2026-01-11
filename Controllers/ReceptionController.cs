using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SDOPL.Core.Application.Reception.Commands;
using SDOPL.Core.Application.Reception.Queries;

namespace SDOPL.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReceptionController : ControllerBase
    {
        private readonly RegisterPatientByPhoneCommandHandler _registerHandler;
        private readonly SearchPatientsQueryHandler _searchHandler;
        private readonly AddPaymentCommandHandler _paymentHandler;
        private readonly AddInvoiceCommandHandler _invoiceHandler;
        private readonly GetDailyAdmissionsReportQueryHandler _reportHandler;

        public ReceptionController(
            RegisterPatientByPhoneCommandHandler registerHandler,
            SearchPatientsQueryHandler searchHandler,
            AddPaymentCommandHandler paymentHandler,
            AddInvoiceCommandHandler invoiceHandler,
            GetDailyAdmissionsReportQueryHandler reportHandler)
        {
            _registerHandler = registerHandler;
            _searchHandler = searchHandler;
            _paymentHandler = paymentHandler;
            _invoiceHandler = invoiceHandler;
            _reportHandler = reportHandler;
        }

        [HttpPost("register-patient")]
        public async Task<IActionResult> RegisterPatient([FromBody] RegisterPatientByPhoneCommand command)
        {
            await _registerHandler.Handle(command);
            return Ok();
        }

        [HttpGet("search-patient")]
        public async Task<IActionResult> SearchPatient([FromQuery] string query)
        {
            var patients = await _searchHandler.Handle(new SearchPatientsQuery(query));
            return Ok(patients);
        }

        [HttpPost("payment")]
        public async Task<IActionResult> AddPayment([FromBody] AddPaymentCommand command)
        {
            await _paymentHandler.Handle(command);
            return Ok();
        }

        [HttpPost("invoice")]
        public async Task<IActionResult> AddInvoice([FromBody] AddInvoiceCommand command)
        {
            await _invoiceHandler.Handle(command);
            return Ok();
        }

        [HttpGet("daily-report")]
        public async Task<IActionResult> GetDailyReport([FromQuery] DateTime date)
        {
            var count = await _reportHandler.Handle(new GetDailyAdmissionsReportQuery(date));
            return Ok(new { admissions = count });
        }
    }
}
