
using Microsoft.EntityFrameworkCore;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Application.Models;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Infrastructure.Data;

namespace PersonalFinanceTracker.Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationDbContext _context;

        public TransactionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Category?> GetCategoryAsync(
            int categoryId,
            int userId)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Id == categoryId &&
                    c.UserId == userId);
        }

        public async Task<Transaction?> GetTransactionAsync(
            int transactionId,
            int userId)
        {
            return await _context.Transactions
                .FirstOrDefaultAsync(t =>
                    t.Id == transactionId &&
                    t.UserId == userId);
        }

        public async Task AddTransactionAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public Task DeleteTransactionAsync(Transaction transaction)
        {
            _context.Transactions.Remove(transaction);
            return Task.CompletedTask;
        }

        public async Task<(List<Transaction> Transactions, int TotalCount)>
            GetTransactionsAsync(
                int userId,
                TransactionFilter filter)
        {
            var query = _context.Transactions
                .AsNoTracking()
                .Where(t => t.UserId == userId);

            if (!string.IsNullOrWhiteSpace(filter.Type))
            {
                query = query.Where(t => t.Type == filter.Type);
            }

            if (filter.CategoryId.HasValue)
            {
                query = query.Where(t =>
                    t.CategoryId == filter.CategoryId.Value);
            }

            if (filter.StartDate.HasValue)
            {
                query = query.Where(t =>
                    t.TransactionDate >= filter.StartDate.Value);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(t =>
                    t.TransactionDate <= filter.EndDate.Value);
            }

            var totalCount = await query.CountAsync();

            var transactions = await query
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.Id)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return (transactions, totalCount);
        }
    }
}
