namespace SDOPL.Core.Application.Reception.Commands
{
    public record AddPaymentCommand(Guid PatientId, decimal Amount, string Method);
}
