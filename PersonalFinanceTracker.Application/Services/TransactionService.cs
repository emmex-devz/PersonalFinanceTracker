
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Application.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repository;

        public TransactionService(ITransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Transaction> CreateTransactionAsync(
            int userId,
            int categoryId,
            string title,
            decimal amount,
            string type,
            string? description,
            DateTime transactionDate)
        {
            var category = await _repository.GetCategoryAsync(
                categoryId, userId);

            if (category == null)
                throw new InvalidOperationException("Category not found.");

            if (category.Type != type)
                throw new InvalidOperationException(
                    "Transaction type must match category type.");

            var transaction = new Transaction
            {
                UserId = userId,
                CategoryId = categoryId,
                Title = title.Trim(),
                Amount = amount,
                Type = type,
                Description = description,
                TransactionDate = transactionDate
            };

            await _repository.AddTransactionAsync(transaction);
            await _repository.SaveChangesAsync();

            return transaction;
        }

        public async Task<bool> UpdateTransactionAsync(
            int userId,
            int transactionId,
            int categoryId,
            string title,
            decimal amount,
            string type,
            string? description,
            DateTime transactionDate)
        {
            var transaction = await _repository.GetTransactionAsync(
                transactionId, userId);

            if (transaction == null)
                return false;

            var category = await _repository.GetCategoryAsync(
                categoryId, userId);

            if (category == null)
                throw new InvalidOperationException("Category not found.");

            if (category.Type != type)
                throw new InvalidOperationException(
                    "Transaction type must match category type.");

            transaction.Title = title.Trim();
            transaction.Amount = amount;
            transaction.Type = type;
            transaction.Description = description;
            transaction.CategoryId = categoryId;
            transaction.TransactionDate = transactionDate;

            await _repository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteTransactionAsync(
            int userId,
            int transactionId)
        {
            var transaction = await _repository.GetTransactionAsync(
                transactionId, userId);

            if (transaction == null)
                return false;

            await _repository.DeleteTransactionAsync(transaction);
            await _repository.SaveChangesAsync();

            return true;
        }
    }
}
