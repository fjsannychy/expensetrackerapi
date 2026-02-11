using Dapper;
using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.Data;
using ExpenseTracker.Models;

namespace ExpenseTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HeadController : ControllerBase
    {
        private readonly DapperContext _context;

        public HeadController(DapperContext context)
        {
            _context = context;
        }
        // 1. GET ALL HEADS: api/heads
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            using var connection = _context.CreateConnection();
            var sql = "SELECT Id, Name FROM Heads";
            var heads = await connection.QueryAsync<Head>(sql);
            return Ok(heads);
        }
        // 2. GET BY ID: api/heads/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = "SELECT Id, Name FROM Heads WHERE Id = @Id";
            var head = await connection.QueryFirstOrDefaultAsync<Head>(sql, new { Id = id });

            if (head == null) return NotFound(new { message = "Expense Head not found" });
            return Ok(head);
        }
        // 3. CREATE HEAD: api/heads
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Head head)
        {
            if (string.IsNullOrEmpty(head.Name)) return BadRequest("Name is required");

            using var connection = _context.CreateConnection();
            // MySQL: LAST_INSERT_ID() | SQL Server: SCOPE_IDENTITY()
            var sql = @"INSERT INTO Heads (Name) VALUES (@Name);
                        SELECT LAST_INSERT_ID();";

            var id = await connection.ExecuteScalarAsync<int>(sql, head);
            head.Id = id;

            return CreatedAtAction(nameof(GetById), new { id = head.Id }, head);
        }
        // 4. UPDATE HEAD: api/heads/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Head head)
        {
            using var connection = _context.CreateConnection();
            var sql = "UPDATE Heads SET Name = @Name WHERE Id = @Id";

            var affectedRows = await connection.ExecuteAsync(sql, new
            {
                Name = head.Name,
                Id = id
            });

            if (affectedRows == 0) return NotFound();
            return NoContent();
        }
        // 5. DELETE HEAD: api/heads/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = "DELETE FROM Heads WHERE Id = @Id";
            var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });

            if (affectedRows == 0) return NotFound();
            return Ok(new { message = "Expense Head deleted successfully" });
        }
    }
}

