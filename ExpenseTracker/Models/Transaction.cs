namespace ExpenseTracker.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int HeadId { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public int TransactionType { get; set; } // e.g., "Income" or "Expense"
    }
}

