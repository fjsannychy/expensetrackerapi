namespace ExpenseTracker.Models
{
    public class View
    {
        public string HeadName { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public int TransactionType { get; set; }
    }
}
