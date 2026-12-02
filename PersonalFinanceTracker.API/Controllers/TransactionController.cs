
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PersonalFinanceTracker.Infrastructure.Data;
using PersonalFinanceTracker.API.DTOs;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TransactionController(ApplicationDbContext context)
        {
            _context = context;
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

            var category = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Id == request.CategoryId &&
                    c.UserId == userId);

            if (category == null)
            {
                return BadRequest(new
                {
                    message = "Category not found."
                });
            }

            if (category.Type != request.Type)
            {
                return BadRequest(new
                {
                    message = "Transaction type must match category type."
                });
            }

            var transaction = new Transaction
            {
                UserId = userId,
                CategoryId = request.CategoryId,
                Title = request.Title.Trim(),
                Amount = request.Amount,
                Type = request.Type,
                Description = request.Description?.Trim(),
                TransactionDate = request.TransactionDate
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            var response = new
            {
                transaction.Id,
                transaction.Title,
                transaction.Amount,
                transaction.Type,
                transaction.Description,
                transaction.CategoryId,
                CategoryName = category.Name,
                transaction.TransactionDate,
                transaction.CreatedAt
            };

            return CreatedAtAction(
                nameof(GetTransactions),
                new { },
                new
                {
                    message = "Transaction created successfully.",
                    transaction = response
                });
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

            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest(new
                {
                    message = "Invalid page or page size."
                });
            }

            if (type != null &&
                type != "Income" &&
                type != "Expense")
            {
                return BadRequest(new
                {
                    message = "Type must be Income or Expense."
                });
            }

            if (startDate.HasValue &&
                endDate.HasValue &&
                startDate > endDate)
            {
                return BadRequest(new
                {
                    message = "Start date cannot be later than end date."
                });
            }

            var query = _context.Transactions
                .Where(t => t.UserId == userId);

            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(t => t.Type == type);

            if (categoryId.HasValue)
                query = query.Where(t => t.CategoryId == categoryId.Value);

            if (startDate.HasValue)
                query = query.Where(t => t.TransactionDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.TransactionDate <= endDate.Value);

            var totalTransactions = await query.CountAsync();

            var transactions = await query
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    t.Id,
                    t.Title,
                    t.Amount,
                    t.Type,
                    t.Description,
                    t.TransactionDate,
                    t.CategoryId
                })
                .ToListAsync();

            return Ok(new
            {
                page,
                pageSize,
                totalTransactions,
                totalPages = (int)Math.Ceiling(
                    (double)totalTransactions / pageSize),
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

            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t =>
                    t.Id == id && t.UserId == userId);

            if (transaction == null)
            {
                return NotFound(new
                {
                    message = "Transaction not found."
                });
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Id == request.CategoryId &&
                    c.UserId == userId);

            if (category == null)
            {
                return BadRequest(new
                {
                    message = "Category not found."
                });
            }

            if (category.Type != request.Type)
            {
                return BadRequest(new
                {
                    message = "Transaction type must match category type."
                });
            }

            transaction.Title = request.Title.Trim();
            transaction.Amount = request.Amount;
            transaction.Type = request.Type;
            transaction.Description = request.Description;
            transaction.CategoryId = request.CategoryId;
            transaction.TransactionDate = request.TransactionDate;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Transaction updated successfully."
            });
        }

        // DELETE TRANSACTION
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var userIdValue = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t =>
                    t.Id == id && t.UserId == userId);

            if (transaction == null)
            {
                return NotFound(new
                {
                    message = "Transaction not found."
                });
            }

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Transaction deleted successfully."
            });
        }
    }
}
