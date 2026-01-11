using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Domain.Abstractions
{
    public interface IPaymentRepository
    {
        Task<IEnumerable<MedicalService>> GetServicesAsync(CancellationToken cancellationToken = default);
        Task AddServiceAsync(MedicalService service, CancellationToken cancellationToken = default);
        Task AddPaymentAsync(Payment payment, CancellationToken cancellationToken = default);

        Task<IEnumerable<Payment>> GetPaymentsAsync(DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default);

        Task<Payment?> GetPaymentByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Invoice?> GetInvoiceByPaymentIdAsync(Guid paymentId, CancellationToken cancellationToken = default);
        Task<FinancialReport> GetFinancialReportAsync(DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default);
    }
}
