
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Application.Models;

namespace PersonalFinanceTracker.Application.Interfaces
{
    public interface ITransactionRepository
    {
        Task<Category?> GetCategoryAsync(int categoryId, int userId);

        Task<Transaction?> GetTransactionAsync(
            int transactionId,
            int userId);

        Task AddTransactionAsync(Transaction transaction);

        Task SaveChangesAsync();

        Task DeleteTransactionAsync(Transaction transaction);

        Task<(List<Transaction> Transactions, int TotalCount)>
            GetTransactionsAsync(
                int userId,
                TransactionFilter filter);
    }
}
