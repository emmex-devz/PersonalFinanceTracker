
using Microsoft.EntityFrameworkCore;
using PersonalFinanceTracker.Application.Interfaces;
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
    }
}
