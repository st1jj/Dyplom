using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SDOPL.Core.Application.Payments.Commands;
using SDOPL.Core.Application.Payments.Queries;

namespace SDOPL.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly GetMedicalServicesQueryHandler _servicesHandler;
        private readonly AddOnlinePaymentCommandHandler _paymentHandler;
        private readonly GetInvoicePdfQueryHandler _invoicePdfHandler;
        private readonly GetFinancialReportQueryHandler _reportHandler;

        public PaymentsController(
            GetMedicalServicesQueryHandler servicesHandler,
            AddOnlinePaymentCommandHandler paymentHandler,
            GetInvoicePdfQueryHandler invoicePdfHandler,
            GetFinancialReportQueryHandler reportHandler)
        {
            _servicesHandler = servicesHandler;
            _paymentHandler = paymentHandler;
            _invoicePdfHandler = invoicePdfHandler;
            _reportHandler = reportHandler;
        }

        [HttpGet("services")]
        public async Task<IActionResult> GetServices()
        {
            var services = await _servicesHandler.Handle(new GetMedicalServicesQuery());
            return Ok(services);
        }

        [HttpPost("online")]
        public async Task<IActionResult> AddOnlinePayment([FromBody] AddOnlinePaymentCommand command)
        {
            await _paymentHandler.Handle(command);
            return Ok();
        }

        [HttpGet("invoice-pdf/{paymentId}")]
        public async Task<IActionResult> GetInvoicePdf(Guid paymentId)
        {
            var pdfBytes = await _invoicePdfHandler.Handle(new GetInvoicePdfQuery(paymentId));
            return File(pdfBytes, "application/pdf", $"invoice_{paymentId}.pdf");
        }

        [HttpGet("report")]
        public async Task<IActionResult> GetFinancialReport([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var report = await _reportHandler.Handle(new GetFinancialReportQuery(from, to));
            return Ok(report);
        }
    }
}
