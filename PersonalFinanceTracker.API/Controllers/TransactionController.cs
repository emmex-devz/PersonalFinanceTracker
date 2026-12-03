
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PersonalFinanceTracker.API.DTOs;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Application.Models;

namespace PersonalFinanceTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        // CREATE TRANSACTION
        [HttpPost]
        public async Task<IActionResult> CreateTransaction(
            CreateTransactionRequestDto request)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            try
            {
                var transaction = await _transactionService.CreateTransactionAsync(
                    userId,
                    request.CategoryId,
                    request.Title,
                    request.Amount,
                    request.Type,
                    request.Description,
                    request.TransactionDate);

                return CreatedAtAction(
                    nameof(GetTransactions),
                    new { },
                    new
                    {
                        message = "Transaction created successfully.",
                        transaction = new
                        {
                            transaction.Id,
                            transaction.Title,
                            transaction.Amount,
                            transaction.Type,
                            transaction.Description,
                            transaction.CategoryId,
                            CategoryName = transaction.Category?.Name,
                            transaction.TransactionDate,
                            transaction.CreatedAt
                        }
                    });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET ALL TRANSACTIONS
        [HttpGet]
        public async Task<IActionResult> GetTransactions(
            int page = 1,
            int pageSize = 10,
            string? type = null,
            int? categoryId = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            try
            {
                var filter = new TransactionFilter
                {
                    Page = page,
                    PageSize = pageSize,
                    Type = type,
                    CategoryId = categoryId,
                    StartDate = startDate,
                    EndDate = endDate
                };

                var result = await _transactionService.GetTransactionsAsync(
                    userId, filter);

                var transactions = result.Transactions.Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Amount,
                    t.Type,
                    t.Description,
                    t.TransactionDate,
                    t.CategoryId
                });

                return Ok(new
                {
                    page,
                    pageSize,
                    totalTransactions = result.TotalCount,
                    totalPages = (int)Math.Ceiling(
                        (double)result.TotalCount / pageSize),
                    filters = new
                    {
                        type,
                        categoryId,
                        startDate,
                        endDate
                    },
                    transactions
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // UPDATE TRANSACTION
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(
            int id,
            UpdateTransactionRequestDto request)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            try
            {
                var updated = await _transactionService.UpdateTransactionAsync(
                    userId,
                    id,
                    request.CategoryId,
                    request.Title,
                    request.Amount,
                    request.Type,
                    request.Description,
                    request.TransactionDate);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Transaction not found."
                    });
                }

                return Ok(new
                {
                    message = "Transaction updated successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE TRANSACTION
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var deleted = await _transactionService.DeleteTransactionAsync(
                userId, id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Transaction not found."
                });
            }

            return Ok(new
            {
                message = "Transaction deleted successfully."
            });
        }
    }
}
