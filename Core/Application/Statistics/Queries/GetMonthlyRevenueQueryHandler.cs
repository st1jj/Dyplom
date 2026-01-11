using SDOPL.Core.Domain.Abstractions;

namespace SDOPL.Core.Application.Statistics.Queries
{
    public class GetMonthlyRevenueQueryHandler
    {
        private readonly IPaymentRepository _repo;
        public GetMonthlyRevenueQueryHandler(IPaymentRepository repo) => _repo = repo;

        public async Task<IDictionary<int, decimal>> Handle(GetMonthlyRevenueQuery query)
        {
            var payments = await _repo.GetPaymentsAsync(query.Year);
            return payments
                .GroupBy(p => p.Date.Month)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));
        }
    }
}
