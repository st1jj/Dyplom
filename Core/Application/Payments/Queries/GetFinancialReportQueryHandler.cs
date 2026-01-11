using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Payments.Queries
{
    public class GetFinancialReportQueryHandler
    {
        private readonly IPaymentRepository _repo;
        public GetFinancialReportQueryHandler(IPaymentRepository repo) => _repo = repo;
        public async Task<FinancialReport> Handle(GetFinancialReportQuery query, CancellationToken ct = default)
            => await _repo.GetFinancialReportAsync(query.From, query.To, ct);
    }
}
