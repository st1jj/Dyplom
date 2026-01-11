using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Payments.Commands
{
    public class AddOnlinePaymentCommandHandler
    {
        private readonly IPaymentRepository _repo;
        public AddOnlinePaymentCommandHandler(IPaymentRepository repo) => _repo = repo;
        public async Task Handle(AddOnlinePaymentCommand cmd, CancellationToken ct = default)
        {
            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                PatientId = cmd.PatientId,
                ServiceId = cmd.ServiceId,
                Amount = cmd.Amount,
                Method = cmd.Method,
                IsPaid = true,
                TransactionId = cmd.TransactionId,
                Date = DateTime.UtcNow
            };
            await _repo.AddPaymentAsync(payment, ct);
        }
    }
}
