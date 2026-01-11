namespace SDOPL.Core.Application.Reception.Commands
{
    public record AddInvoiceCommand(Guid PaymentId, string Type, string Number);
}
