using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Reception.Commands
{
    public class AddPaymentCommandHandler
    {
        private readonly IReceptionRepository _repo;
        public AddPaymentCommandHandler(IReceptionRepository repo) => _repo = repo;
        public async Task Handle(AddPaymentCommand cmd, CancellationToken ct = default)
        {
            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                PatientId = cmd.PatientId,
                Amount = cmd.Amount,
                Method = cmd.Method,
                Date = DateTime.UtcNow,
                IsPaid = true
            };
            await _repo.AddPaymentAsync(payment, ct);
        }
    }
}
