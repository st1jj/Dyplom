namespace SDOPL.Core.Application.Payments.Queries
{
    public record GetFinancialReportQuery(DateTime? From = null, DateTime? To = null);
}
