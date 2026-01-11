using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Reception.Commands
{
    public class AddInvoiceCommandHandler
    {
        private readonly IReceptionRepository _repo;
        public AddInvoiceCommandHandler(IReceptionRepository repo) => _repo = repo;
        public async Task Handle(AddInvoiceCommand cmd, CancellationToken ct = default)
        {
            var invoice = new Invoice
            {
                Id = Guid.NewGuid(),
                PaymentId = cmd.PaymentId,
                Type = cmd.Type,
                Number = cmd.Number,
                IssuedAt = DateTime.UtcNow
            };
            await _repo.AddInvoiceAsync(invoice, ct);
        }
    }
}
