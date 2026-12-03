using Microsoft.EntityFrameworkCore;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Infrastructure.Data;

namespace PersonalFinanceTracker.Infrastructure.Repositories
{
    public class FinancialSummaryRepository : IFinancialSummaryRepository
    {
        private readonly ApplicationDbContext _context;

        public FinancialSummaryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(decimal TotalIncome, decimal TotalExpenses)>
            GetSummaryAsync(int userId)
        {
            var transactions = _context.Transactions
                .Where(t => t.UserId == userId);

            var totalIncome = await transactions
                .Where(t => t.Type == "Income")
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            var totalExpenses = await transactions
                .Where(t => t.Type == "Expense")
                .SumAsync(t => (decimal?)t.Amount) ?? 0;

            return (totalIncome, totalExpenses);
        }

        public async Task<(decimal TotalIncome, decimal TotalExpenses, int TransactionCount)>
            GetMonthlySummaryAsync(int userId, int year, int month)
        {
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

            return (totalIncome, totalExpenses, transactionCount);
        }
    }
}