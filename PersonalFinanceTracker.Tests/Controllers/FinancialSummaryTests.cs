
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceTracker.API.Controllers;
using PersonalFinanceTracker.Application.Services;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Infrastructure.Data;
using PersonalFinanceTracker.Infrastructure.Repositories;
using System.Security.Claims;
using Xunit;

namespace PersonalFinanceTracker.Tests.Controllers
{
    public class FinancialSummaryTests
    {
        private static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private static async Task SeedBaseData(ApplicationDbContext context)
        {
            context.Users.AddRange(
                new User
                {
                    Id = 1,
                    FullName = "User One",
                    Email = "user1@example.com"
                },
                new User
                {
                    Id = 2,
                    FullName = "User Two",
                    Email = "user2@example.com"
                }
            );

            context.Categories.AddRange(
                new Category
                {
                    Id = 1,
                    UserId = 1,
                    Name = "Salary",
                    Type = "Income"
                },
                new Category
                {
                    Id = 2,
                    UserId = 1,
                    Name = "Food",
                    Type = "Expense"
                },
                new Category
                {
                    Id = 3,
                    UserId = 2,
                    Name = "Salary",
                    Type = "Income"
                }
            );

            await context.SaveChangesAsync();
        }

        private static FinancialSummaryController CreateController(
            ApplicationDbContext context,
            int? userId = 1)
        {
            var repository = new FinancialSummaryRepository(context);
            var service = new FinancialSummaryService(repository);
            var controller = new FinancialSummaryController(service);

            var claims = userId.HasValue
                ? new List<Claim>
                {
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        userId.Value.ToString())
                }
                : new List<Claim>();

            var identity = new ClaimsIdentity(claims);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            };

            return controller;
        }

        [Fact]
        public async Task GetSummary_WithTransactions_ReturnsCorrectTotals()
        {
            using var context = CreateContext();
            await SeedBaseData(context);

            context.Transactions.AddRange(
                new Transaction
                {
                    Id = 1,
                    UserId = 1,
                    CategoryId = 1,
                    Title = "Salary",
                    Amount = 250000,
                    Type = "Income",
                    TransactionDate = new DateTime(2026, 11, 1)
                },
                new Transaction
                {
                    Id = 2,
                    UserId = 1,
                    CategoryId = 2,
                    Title = "Groceries",
                    Amount = 18000,
                    Type = "Expense",
                    TransactionDate = new DateTime(2026, 11, 5)
                },
                new Transaction
                {
                    Id = 3,
                    UserId = 1,
                    CategoryId = 1,
                    Title = "Freelance",
                    Amount = 50000,
                    Type = "Income",
                    TransactionDate = new DateTime(2026, 11, 10)
                }
            );

            await context.SaveChangesAsync();

            var controller = CreateController(context);
            var result = await controller.GetSummary();

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(300000m, okResult.Value!
                .GetType().GetProperty("totalIncome")!.GetValue(okResult.Value));

            Assert.Equal(18000m, okResult.Value
                .GetType().GetProperty("totalExpenses")!.GetValue(okResult.Value));

            Assert.Equal(282000m, okResult.Value
                .GetType().GetProperty("balance")!.GetValue(okResult.Value));
        }

        [Fact]
        public async Task GetSummary_ExcludesAnotherUsersTransactions()
        {
            using var context = CreateContext();
            await SeedBaseData(context);

            context.Transactions.AddRange(
                new Transaction
                {
                    Id = 1,
                    UserId = 1,
                    CategoryId = 1,
                    Title = "My Salary",
                    Amount = 100000,
                    Type = "Income",
                    TransactionDate = DateTime.UtcNow
                },
                new Transaction
                {
                    Id = 2,
                    UserId = 2,
                    CategoryId = 3,
                    Title = "Other User Salary",
                    Amount = 900000,
                    Type = "Income",
                    TransactionDate = DateTime.UtcNow
                }
            );

            await context.SaveChangesAsync();

            var controller = CreateController(context, 1);
            var result = await controller.GetSummary();

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(100000m, okResult.Value!
                .GetType().GetProperty("totalIncome")!.GetValue(okResult.Value));
        }

        [Fact]
        public async Task GetSummary_WithNoTransactions_ReturnsZeroTotals()
        {
            using var context = CreateContext();
            await SeedBaseData(context);

            var controller = CreateController(context);
            var result = await controller.GetSummary();

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(0m, okResult.Value!
                .GetType().GetProperty("totalIncome")!.GetValue(okResult.Value));

            Assert.Equal(0m, okResult.Value
                .GetType().GetProperty("totalExpenses")!.GetValue(okResult.Value));

            Assert.Equal(0m, okResult.Value
                .GetType().GetProperty("balance")!.GetValue(okResult.Value));
        }

        [Fact]
        public async Task GetSummary_WithoutUserClaim_ReturnsUnauthorized()
        {
            using var context = CreateContext();

            var controller = CreateController(context, null);
            var result = await controller.GetSummary();

            Assert.IsType<UnauthorizedResult>(result);
        }

        [Fact]
        public async Task GetMonthlySummary_ReturnsCorrectMonthlyTotals()
        {
            using var context = CreateContext();
            await SeedBaseData(context);

            context.Transactions.AddRange(
                new Transaction
                {
                    Id = 1,
                    UserId = 1,
                    CategoryId = 1,
                    Title = "November Salary",
                    Amount = 250000,
                    Type = "Income",
                    TransactionDate = new DateTime(2026, 11, 1)
                },
                new Transaction
                {
                    Id = 2,
                    UserId = 1,
                    CategoryId = 2,
                    Title = "November Groceries",
                    Amount = 18000,
                    Type = "Expense",
                    TransactionDate = new DateTime(2026, 11, 15)
                },
                new Transaction
                {
                    Id = 3,
                    UserId = 1,
                    CategoryId = 1,
                    Title = "December Salary",
                    Amount = 300000,
                    Type = "Income",
                    TransactionDate = new DateTime(2026, 12, 1)
                }
            );

            await context.SaveChangesAsync();

            var controller = CreateController(context);
            var result = await controller.GetMonthlySummary(2026, 11);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = okResult.Value!;

            Assert.Equal(2026, response.GetType()
                .GetProperty("year")!.GetValue(response));

            Assert.Equal(11, response.GetType()
                .GetProperty("month")!.GetValue(response));

            Assert.Equal(250000m, response.GetType()
                .GetProperty("totalIncome")!.GetValue(response));

            Assert.Equal(18000m, response.GetType()
                .GetProperty("totalExpenses")!.GetValue(response));

            Assert.Equal(232000m, response.GetType()
                .GetProperty("balance")!.GetValue(response));

            Assert.Equal(2, response.GetType()
                .GetProperty("transactionCount")!.GetValue(response));
        }

        [Fact]
        public async Task GetMonthlySummary_ExcludesAnotherUsersTransactions()
        {
            using var context = CreateContext();
            await SeedBaseData(context);

            context.Transactions.AddRange(
                new Transaction
                {
                    Id = 1,
                    UserId = 1,
                    CategoryId = 1,
                    Title = "My Salary",
                    Amount = 100000,
                    Type = "Income",
                    TransactionDate = new DateTime(2026, 11, 10)
                },
                new Transaction
                {
                    Id = 2,
                    UserId = 2,
                    CategoryId = 3,
                    Title = "Other User Salary",
                    Amount = 500000,
                    Type = "Income",
                    TransactionDate = new DateTime(2026, 11, 10)
                }
            );

            await context.SaveChangesAsync();

            var controller = CreateController(context, 1);
            var result = await controller.GetMonthlySummary(2026, 11);

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(100000m, okResult.Value!
                .GetType().GetProperty("totalIncome")!.GetValue(okResult.Value));

            Assert.Equal(1, okResult.Value
                .GetType().GetProperty("transactionCount")!.GetValue(okResult.Value));
        }

        [Theory]
        [InlineData(2026, 0)]
        [InlineData(2026, 13)]
        [InlineData(0, 11)]
        [InlineData(10000, 11)]
        public async Task GetMonthlySummary_WithInvalidDate_ReturnsBadRequest(
            int year,
            int month)
        {
            using var context = CreateContext();

            var controller = CreateController(context);
            var result = await controller.GetMonthlySummary(year, month);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        [Fact]
        public async Task GetMonthlySummary_WithoutUserClaim_ReturnsUnauthorized()
        {
            using var context = CreateContext();

            var controller = CreateController(context, null);
            var result = await controller.GetMonthlySummary(2026, 11);

            Assert.IsType<UnauthorizedResult>(result);
        }
    }
}
