using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Payments.Queries
{
    public class GetInvoicePdfQueryHandler
    {
        private readonly IPaymentRepository _repo;
        public GetInvoicePdfQueryHandler(IPaymentRepository repo) => _repo = repo;
        public async Task<byte[]> Handle(GetInvoicePdfQuery query, CancellationToken ct = default)
        {
            var invoice = await _repo.GetInvoiceByPaymentIdAsync(query.PaymentId, ct);

            if (invoice == null)
                throw new Exception($"Invoice not found for PaymentId={query.PaymentId}");

            
            QuestPDF.Settings.License = LicenseType.Community;

            var document = new InvoicePdfDocument(invoice);

           
            byte[] pdfBytes = document.GeneratePdf();

            return pdfBytes;
        }
    }
}
