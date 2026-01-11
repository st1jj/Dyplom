using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Domain.Abstractions
{
    public interface IReceptionRepository
    {
        Task RegisterPatientAsync(Patient patient, CancellationToken cancellationToken = default);
        Task<IEnumerable<Patient>> SearchPatientsAsync(string query, CancellationToken cancellationToken = default);
        Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default);
        Task<IEnumerable<Payment>> GetPaymentsAsync(DateTime? date = null, CancellationToken cancellationToken = default);
        Task AddInvoiceAsync(Invoice invoice, CancellationToken cancellationToken = default);
        Task<IEnumerable<Invoice>> GetInvoicesAsync(DateTime? date = null, CancellationToken cancellationToken = default);
        Task<int> GetDailyAdmissionsAsync(DateTime date, CancellationToken cancellationToken = default);
    }
}
