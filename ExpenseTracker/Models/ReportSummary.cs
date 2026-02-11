namespace ExpenseTracker.Models
{
    public class ReportSummary
    {
        public IEnumerable<View> Transactions { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal NetBalance => TotalIncome - TotalExpense;
    }
}
