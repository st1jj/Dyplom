namespace SDOPL.Core.Domain.Entities
{
    public class FinancialReport
    {
        public decimal TotalIncome { get; set; }
        public decimal AverageVisitCost { get; set; }
        public Dictionary<Guid, int> DoctorLoad { get; set; } = new();
    }
}
