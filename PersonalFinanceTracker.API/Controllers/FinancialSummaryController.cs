
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PersonalFinanceTracker.Infrastructure.Data;

namespace PersonalFinanceTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FinancialSummaryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FinancialSummaryController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // GET OVERALL FINANCIAL SUMMARY
        [HttpGet]
        public async Task<IActionResult> GetSummary()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var totalIncome = await _context.Transactions
                .Where(t => t.UserId == userId && t.Type == "Income")
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            var totalExpenses = await _context.Transactions
                .Where(t => t.UserId == userId && t.Type == "Expense")
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            return Ok(new
            {
                totalIncome,
                totalExpenses,
                balance = totalIncome - totalExpenses
            });
        }

        // GET MONTHLY FINANCIAL SUMMARY
        [HttpGet("monthly")]
        public async Task<IActionResult> GetMonthlySummary(
            int year,
            int month)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            if (year < 1 || year > 9999 || month < 1 || month > 12)
            {
                return BadRequest(new
                {
                    message = "Please provide a valid year and month."
                });
            }

            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1);

            var transactions = _context.Transactions
                .Where(t =>
                    t.UserId == userId &&
                    t.TransactionDate >= startDate &&
                    t.TransactionDate < endDate);

            var totalIncome = await transactions
                .Where(t => t.Type == "Income")
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            var totalExpenses = await transactions
                .Where(t => t.Type == "Expense")
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            var transactionCount = await transactions.CountAsync();

            return Ok(new
            {
                year,
                month,
                totalIncome,
                totalExpenses,
                balance = totalIncome - totalExpenses,
                transactionCount
            });
        }
    }
}
