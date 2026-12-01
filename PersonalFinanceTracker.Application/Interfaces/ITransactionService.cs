
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Application.Interfaces
{
    public interface ITransactionService
    {
        Task<Transaction> CreateTransactionAsync(
            int userId,
            int categoryId,
            string title,
            decimal amount,
            string type,
            string? description,
            DateTime transactionDate);

        Task<bool> UpdateTransactionAsync(
            int userId,
            int transactionId,
            int categoryId,
            string title,
            decimal amount,
            string type,
            string? description,
            DateTime transactionDate);

        Task<bool> DeleteTransactionAsync(
            int userId,
            int transactionId);
    }
}
