using Dapper;
using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.Data;
using ExpenseTracker.Models;

namespace ExpenseTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : Controller
    {
        private readonly DapperContext _context;

        public TransactionController(DapperContext context)
        {
            _context = context;
        }
        // 1. GET ALL TRANSACTIONS
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            using var connection = _context.CreateConnection();
            // We join with Heads to get the Name of the category if needed
            var sql = @"SELECT 
                        t.*, h.Name HeadName
                        FROM transactions t 
                        INNER JOIN heads h ON h.Id = t.HeadId ";
            var transactions = await connection.QueryAsync<TransactionView>(sql);
            return Ok(transactions);
        }

        // GET REPORT (Date to Date)
        [HttpGet("report")]
        public async Task<IActionResult> GetReport(DateTime startDate, DateTime endDate)
        {
            using var connection = _context.CreateConnection();

            
            var listSql = @"SELECT t.*, h.Name HeadName
                    FROM transactions t 
                    INNER JOIN heads h ON h.Id = t.HeadId 
                    WHERE t.TransactionDate BETWEEN @StartDate AND @EndDate
                    ORDER BY t.TransactionDate DESC";

            var incomeSql = @"SELECT SUM(Amount) 
                      FROM transactions 
                      WHERE TransactionType = 0 
                      AND TransactionDate BETWEEN @StartDate AND @EndDate";

            var expenseSql = @"SELECT SUM(Amount) 
                       FROM transactions 
                       WHERE TransactionType = 1 
                       AND TransactionDate BETWEEN @StartDate AND @EndDate";

            
            var transactions = await connection.QueryAsync<View>(listSql, new { StartDate = startDate, EndDate = endDate });

            var totalIncome = await connection.ExecuteScalarAsync<decimal?>(incomeSql, new { StartDate = startDate, EndDate = endDate }) ?? 0;
            var totalExpense = await connection.ExecuteScalarAsync<decimal?>(expenseSql, new { StartDate = startDate, EndDate = endDate }) ?? 0;

            return Ok(new
            {
                Transactions = transactions,
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                NetBalance = totalIncome - totalExpense
            });
        }
        // 2. GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = @"SELECT 
                        t.*, h.Name HeadName
                        FROM transactions t 
                        INNER JOIN heads h ON h.Id = t.HeadId
                        WHERE t.Id = @Id";
            var transaction = await connection.QueryFirstOrDefaultAsync<TransactionView>(sql, new { Id = id });

            if (transaction == null) return NotFound(new { message = "Transaction not found" });
            return Ok(transaction);
        }
       
        // 3. CREATE TRANSACTION
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Transaction transaction)
        {
            // Basic Validation
            if (transaction.Amount <= 0) return BadRequest("Amount must be greater than zero");
            if (transaction.HeadId <= 0) return BadRequest("Valid HeadId is required");

            using var connection = _context.CreateConnection();

            var sql = @"INSERT INTO Transactions (HeadId, Amount, TransactionDate, TransactionType) 
                        VALUES (@HeadId, @Amount, @TransactionDate, @TransactionType);
                        SELECT LAST_INSERT_ID();";

            var id = await connection.ExecuteScalarAsync<int>(sql, transaction);
            transaction.Id = id;

            return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
        }
        // 4. UPDATE TRANSACTION
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Transaction transaction)
        {
            using var connection = _context.CreateConnection();
            var sql = @"UPDATE Transactions 
                        SET HeadId = @HeadId, 
                            Amount = @Amount, 
                            TransactionDate = @TransactionDate, 
                            TransactionType = @TransactionType 
                        WHERE Id = @Id";

            var affectedRows = await connection.ExecuteAsync(sql, new
            {
                transaction.HeadId,
                transaction.Amount,
                transaction.TransactionDate,
                transaction.TransactionType,
                Id = id
            });

            if (affectedRows == 0) return NotFound();
            return NoContent();
        }
        // 5. DELETE TRANSACTION
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = "DELETE FROM Transactions WHERE Id = @Id";
            var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });

            if (affectedRows == 0) return NotFound();
            return Ok(new { message = "Transaction deleted successfully" });
        }

    }
}
