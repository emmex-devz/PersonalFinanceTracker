using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PersonalFinanceTracker.Application.Interfaces;

namespace PersonalFinanceTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FinancialSummaryController : ControllerBase
    {
        private readonly IFinancialSummaryService _summaryService;

        public FinancialSummaryController(
            IFinancialSummaryService summaryService)
        {
            _summaryService = summaryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetSummary()
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var summary = await _summaryService.GetSummaryAsync(userId);

            return Ok(new
            {
                totalIncome = summary.TotalIncome,
                totalExpenses = summary.TotalExpenses,
                balance = summary.TotalIncome - summary.TotalExpenses
            });
        }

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

            var summary = await _summaryService.GetMonthlySummaryAsync(
                userId, year, month);

            return Ok(new
            {
                year,
                month,
                totalIncome = summary.TotalIncome,
                totalExpenses = summary.TotalExpenses,
                balance = summary.TotalIncome - summary.TotalExpenses,
                transactionCount = summary.TransactionCount
            });
        }
    }
}