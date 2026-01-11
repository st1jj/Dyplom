using Microsoft.EntityFrameworkCore;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Infrastructure.Persistence
{
    public class ReceptionRepository : IReceptionRepository
    {
        private readonly SDOPLDbContext _context;
        public ReceptionRepository(SDOPLDbContext context) => _context = context;

        public async Task RegisterPatientAsync(Patient patient, CancellationToken cancellationToken = default)
        {
            _context.Patients.Add(patient);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Patient>> SearchPatientsAsync(string query, CancellationToken cancellationToken = default)
        {
            return await _context.Patients
                .Where(p => p.Name.Contains(query) || p.Email.Contains(query) || p.Phone.Contains(query))
                .ToListAsync(cancellationToken);
        }

        public async Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsAsync(DateTime? date = null, CancellationToken cancellationToken = default)
        {
            var payments = _context.Payments.Include(p => p.Patient).AsQueryable();
            if (date.HasValue)
                payments = payments.Where(p => p.Date.Date == date.Value.Date);
            return await payments.ToListAsync(cancellationToken);
        }

        public async Task AddInvoiceAsync(Invoice invoice, CancellationToken cancellationToken = default)
        {
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Invoice>> GetInvoicesAsync(DateTime? date = null, CancellationToken cancellationToken = default)
        {
            var invoices = _context.Invoices.Include(i => i.Payment).ThenInclude(p => p.Patient).AsQueryable();
            if (date.HasValue)
                invoices = invoices.Where(i => i.IssuedAt.Date == date.Value.Date);
            return await invoices.ToListAsync(cancellationToken);
        }

        public async Task<int> GetDailyAdmissionsAsync(DateTime date, CancellationToken cancellationToken = default)
        {
            return await _context.Visits.CountAsync(v => v.Date.Date == date.Date, cancellationToken);
        }
    }
}
