using Microsoft.EntityFrameworkCore;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Infrastructure.Persistence
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly SDOPLDbContext _context;
        public PaymentRepository(SDOPLDbContext context) => _context = context;

        public async Task<IEnumerable<MedicalService>> GetServicesAsync(CancellationToken cancellationToken = default)
            => await _context.MedicalServices.ToListAsync(cancellationToken);

        public async Task AddServiceAsync(MedicalService service, CancellationToken cancellationToken = default)
        {
            _context.MedicalServices.Add(service);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsAsync(DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Payments.Include(p => p.Service).Include(p => p.Patient).AsQueryable();
            if (from.HasValue) query = query.Where(p => p.Date >= from.Value);
            if (to.HasValue) query = query.Where(p => p.Date <= to.Value);
            return await query.ToListAsync(cancellationToken);
        }

        public async Task<Payment?> GetPaymentByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => await _context.Payments.Include(p => p.Service).Include(p => p.Patient).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        public async Task<Invoice?> GetInvoiceByPaymentIdAsync(Guid paymentId, CancellationToken cancellationToken = default)
            => await _context.Invoices.Include(i => i.Payment).FirstOrDefaultAsync(i => i.PaymentId == paymentId, cancellationToken);

        public async Task<FinancialReport> GetFinancialReportAsync(DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default)
        {
            var payments = await GetPaymentsAsync(from, to, cancellationToken);
            var total = payments.Sum(p => p.Amount);
            var avg = payments.Any() ? payments.Average(p => p.Amount) : 0;
            var doctorLoad = payments.GroupBy(p => p.ServiceId).Select(g => new { ServiceId = g.Key, Count = g.Count() }).ToList();
            return new FinancialReport
            {
                TotalIncome = total,
                AverageVisitCost = avg,
                DoctorLoad = doctorLoad.ToDictionary(x => x.ServiceId, x => x.Count)
            };
        }
    }
}
