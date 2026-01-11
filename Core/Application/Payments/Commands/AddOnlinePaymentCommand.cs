namespace SDOPL.Core.Application.Payments.Commands
{
    public record AddOnlinePaymentCommand(Guid PatientId, Guid ServiceId, decimal Amount, string Method, string TransactionId);
}
