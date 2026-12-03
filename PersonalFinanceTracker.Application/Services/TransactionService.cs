
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Application.Models;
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
                Description = description?.Trim(),
                TransactionDate = transactionDate,
                Category = category
            };

            await _repository.AddTransactionAsync(transaction);
            await _repository.SaveChangesAsync();

            return transaction;
        }

        public async Task<(List<Transaction> Transactions, int TotalCount)>
            GetTransactionsAsync(
                int userId,
                TransactionFilter filter)
        {
            if (filter.Page < 1)
                throw new ArgumentException("Page must be greater than zero.");

            if (filter.PageSize < 1 || filter.PageSize > 100)
                throw new ArgumentException("Page size must be between 1 and 100.");

            if (filter.Type != null &&
                filter.Type != "Income" &&
                filter.Type != "Expense")
            {
                throw new ArgumentException(
                    "Type must be Income or Expense.");
            }

            if (filter.StartDate.HasValue &&
                filter.EndDate.HasValue &&
                filter.StartDate > filter.EndDate)
            {
                throw new ArgumentException(
                    "Start date cannot be later than end date.");
            }

            return await _repository.GetTransactionsAsync(
                userId, filter);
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
            transaction.Category = category;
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
