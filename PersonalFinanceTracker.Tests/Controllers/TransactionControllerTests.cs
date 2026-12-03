
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceTracker.API.Controllers;
using PersonalFinanceTracker.API.DTOs;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Application.Models;
using PersonalFinanceTracker.Application.Services;
using PersonalFinanceTracker.Domain.Entities;
using System.Collections;
using System.Security.Claims;
using Xunit;

namespace PersonalFinanceTracker.Tests.Controllers
{
    public class TransactionControllerTests
    {
        private static (TransactionController Controller, FakeTransactionRepository Repository)
            CreateTestController(int userId = 1)
        {
            var repository = new FakeTransactionRepository();
            var service = new TransactionService(repository);
            var controller = new TransactionController(service);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString())
            };

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(claims))
                }
            };

            return (controller, repository);
        }

        private static Category CreateCategory(
            int id = 1,
            int userId = 1,
            string name = "Food",
            string type = "Expense")
        {
            return new Category
            {
                Id = id,
                UserId = userId,
                Name = name,
                Type = type
            };
        }

        private static Transaction CreateTransaction(
            int id,
            int userId = 1,
            int categoryId = 1,
            string title = "Bought groceries",
            decimal amount = 15000,
            string type = "Expense",
            DateTime? date = null)
        {
            return new Transaction
            {
                Id = id,
                UserId = userId,
                CategoryId = categoryId,
                Title = title,
                Amount = amount,
                Type = type,
                TransactionDate = date ?? DateTime.UtcNow
            };
        }

        [Fact]
        public async Task CreateTransaction_WithValidDetails_ReturnsCreated()
        {
            var (controller, repository) = CreateTestController();

            var category = CreateCategory();
            repository.Categories.Add(category);

            var request = new CreateTransactionRequestDto
            {
                Title = "Bought groceries",
                Amount = 15000,
                Type = "Expense",
                Description = "Weekly food shopping",
                CategoryId = 1,
                TransactionDate = DateTime.UtcNow
            };

            var result = await controller.CreateTransaction(request);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);

            Assert.Equal(201, createdResult.StatusCode);
            Assert.Equal(
                nameof(TransactionController.GetTransactions),
                createdResult.ActionName);

            var responseType = createdResult.Value!.GetType();
            var transaction = responseType
                .GetProperty("transaction")!
                .GetValue(createdResult.Value)!;

            var transactionType = transaction.GetType();

            Assert.Equal(1, transactionType.GetProperty("Id")!.GetValue(transaction));
            Assert.Equal("Bought groceries", transactionType.GetProperty("Title")!.GetValue(transaction));
            Assert.Equal(15000m, transactionType.GetProperty("Amount")!.GetValue(transaction));
            Assert.Equal("Expense", transactionType.GetProperty("Type")!.GetValue(transaction));
            Assert.Equal("Food", transactionType.GetProperty("CategoryName")!.GetValue(transaction));

            Assert.Null(transactionType.GetProperty("Category"));
            Assert.Null(transactionType.GetProperty("User"));

            Assert.Single(repository.Transactions);
            Assert.Equal(1, repository.Transactions[0].UserId);
            Assert.Equal(1, repository.Transactions[0].CategoryId);
        }

        [Fact]
        public async Task CreateTransaction_WithAnotherUsersCategory_ReturnsBadRequest()
        {
            var (controller, repository) = CreateTestController(userId: 2);

            repository.Categories.Add(CreateCategory(userId: 1));

            var request = new CreateTransactionRequestDto
            {
                Title = "Bought groceries",
                Amount = 15000,
                Type = "Expense",
                CategoryId = 1,
                TransactionDate = DateTime.UtcNow
            };

            var result = await controller.CreateTransaction(request);

            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Empty(repository.Transactions);
        }

        [Fact]
        public async Task UpdateTransaction_WithValidDetails_ReturnsSuccess()
        {
            var (controller, repository) = CreateTestController();

            repository.Categories.Add(CreateCategory());

            repository.Transactions.Add(
                CreateTransaction(1, title: "Old groceries", amount: 10000));

            var request = new UpdateTransactionRequestDto
            {
                Title = "Updated groceries",
                Amount = 18000,
                Type = "Expense",
                CategoryId = 1,
                TransactionDate = DateTime.UtcNow
            };

            var result = await controller.UpdateTransaction(1, request);

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);
            Assert.Equal("Updated groceries", repository.Transactions[0].Title);
            Assert.Equal(18000, repository.Transactions[0].Amount);
        }

        [Fact]
        public async Task DeleteTransaction_WithValidId_ReturnsSuccess()
        {
            var (controller, repository) = CreateTestController();

            repository.Transactions.Add(CreateTransaction(1));

            var result = await controller.DeleteTransaction(1);

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);
            Assert.Empty(repository.Transactions);
        }

        [Fact]
        public async Task DeleteTransaction_BelongingToAnotherUser_ReturnsNotFound()
        {
            var (controller, repository) = CreateTestController(userId: 2);

            repository.Transactions.Add(
                CreateTransaction(1, userId: 1));

            var result = await controller.DeleteTransaction(1);

            Assert.IsType<NotFoundObjectResult>(result);
            Assert.Single(repository.Transactions);
            Assert.Equal(1, repository.Transactions[0].UserId);
        }

        [Fact]
        public async Task CreateTransaction_WithMismatchedCategoryType_ReturnsBadRequest()
        {
            var (controller, repository) = CreateTestController();

            repository.Categories.Add(
                CreateCategory(name: "Salary", type: "Income"));

            var request = new CreateTransactionRequestDto
            {
                Title = "Bought groceries",
                Amount = 15000,
                Type = "Expense",
                CategoryId = 1,
                TransactionDate = DateTime.UtcNow
            };

            var result = await controller.CreateTransaction(request);

            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Empty(repository.Transactions);
        }

        [Fact]
        public async Task GetTransactions_WithPageSizeTwo_ReturnsOnlyTwoTransactions()
        {
            var (controller, repository) = CreateTestController();

            repository.Transactions.AddRange(
                CreateTransaction(1, title: "Transaction One",
                    date: new DateTime(2026, 11, 25)),
                CreateTransaction(2, title: "Transaction Two",
                    amount: 7000, date: new DateTime(2026, 11, 26)),
                CreateTransaction(3, title: "Transaction Three",
                    amount: 9000, date: new DateTime(2026, 11, 27))
            );

            var result = await controller.GetTransactions(
                page: 1,
                pageSize: 2);

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            var response = okResult.Value!;
            var responseType = response.GetType();

            var transactions = responseType
                .GetProperty("transactions")!
                .GetValue(response) as IEnumerable;

            var totalTransactions = responseType
                .GetProperty("totalTransactions")!
                .GetValue(response);

            var totalPages = responseType
                .GetProperty("totalPages")!
                .GetValue(response);

            Assert.NotNull(transactions);
            Assert.Equal(2, transactions.Cast<object>().Count());
            Assert.Equal(3, totalTransactions);
            Assert.Equal(2, totalPages);
        }

        [Fact]
        public async Task GetTransactions_WithIncomeFilter_ReturnsOnlyIncomeTransactions()
        {
            var (controller, repository) = CreateTestController();

            repository.Transactions.AddRange(
                CreateTransaction(1, title: "Bought groceries",
                    amount: 15000, type: "Expense"),
                CreateTransaction(2, title: "Monthly salary",
                    amount: 250000, type: "Income")
            );

            var result = await controller.GetTransactions(
                page: 1,
                pageSize: 10,
                type: "Income");

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            var response = okResult.Value!;
            var transactions = response.GetType()
                .GetProperty("transactions")!
                .GetValue(response) as IEnumerable;

            Assert.NotNull(transactions);

            var returnedTransactions = transactions.Cast<object>().ToList();

            Assert.Single(returnedTransactions);

            var returnedType = returnedTransactions[0]
                .GetType()
                .GetProperty("Type")!
                .GetValue(returnedTransactions[0]);

            Assert.Equal("Income", returnedType);
        }

        [Fact]
        public async Task UpdateTransaction_BelongingToAnotherUser_ReturnsNotFound()
        {
            var (controller, repository) = CreateTestController(userId: 2);

            repository.Categories.Add(
                CreateCategory(id: 2, userId: 2, name: "Transport"));

            repository.Transactions.Add(
                CreateTransaction(1, userId: 1,
                    title: "Original groceries", amount: 15000));

            var request = new UpdateTransactionRequestDto
            {
                Title = "Attempted modification",
                Amount = 500000,
                Type = "Expense",
                CategoryId = 2,
                TransactionDate = new DateTime(2026, 11, 25)
            };

            var result = await controller.UpdateTransaction(1, request);

            Assert.IsType<NotFoundObjectResult>(result);

            var originalTransaction = Assert.Single(repository.Transactions);

            Assert.Equal("Original groceries", originalTransaction.Title);
            Assert.Equal(15000, originalTransaction.Amount);
            Assert.Equal(1, originalTransaction.UserId);
        }
    }

    // Lightweight in-memory repository for controller tests.
    // Uses the real TransactionService.
    public class FakeTransactionRepository : ITransactionRepository
    {
        public List<Category> Categories { get; } = new();

        public List<Transaction> Transactions { get; } = new();

        public Task<Category?> GetCategoryAsync(int categoryId, int userId)
        {
            var category = Categories.FirstOrDefault(c =>
                c.Id == categoryId && c.UserId == userId);

            return Task.FromResult(category);
        }

        public Task<Transaction?> GetTransactionAsync(
            int transactionId,
            int userId)
        {
            var transaction = Transactions.FirstOrDefault(t =>
                t.Id == transactionId && t.UserId == userId);

            return Task.FromResult(transaction);
        }

        public Task AddTransactionAsync(Transaction transaction)
        {
            transaction.Id = Transactions.Count == 0
                ? 1
                : Transactions.Max(t => t.Id) + 1;

            Transactions.Add(transaction);

            return Task.CompletedTask;
        }

        public Task SaveChangesAsync()
        {
            return Task.CompletedTask;
        }

        public Task DeleteTransactionAsync(Transaction transaction)
        {
            Transactions.Remove(transaction);

            return Task.CompletedTask;
        }

        public Task<(List<Transaction> Transactions, int TotalCount)>
            GetTransactionsAsync(int userId, TransactionFilter filter)
        {
            var query = Transactions
                .Where(t => t.UserId == userId);

            if (!string.IsNullOrWhiteSpace(filter.Type))
                query = query.Where(t => t.Type == filter.Type);

            if (filter.CategoryId.HasValue)
                query = query.Where(t => t.CategoryId == filter.CategoryId.Value);

            if (filter.StartDate.HasValue)
                query = query.Where(t =>
                    t.TransactionDate >= filter.StartDate.Value);

            if (filter.EndDate.HasValue)
                query = query.Where(t =>
                    t.TransactionDate <= filter.EndDate.Value);

            var totalCount = query.Count();

            var transactions = query
                .OrderByDescending(t => t.TransactionDate)
                .ThenByDescending(t => t.Id)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToList();

            return Task.FromResult((transactions, totalCount));
        }
    }
}
