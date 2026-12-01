
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Infrastructure.Data;
using Xunit;

namespace PersonalFinanceTracker.Tests.Integration;

public class FinancialSummaryIntegrationTests
{
    [Fact]
    public async Task GetSummary_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/FinancialSummary");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetSummary_WithAuthentication_ReturnsZeroTotals()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Test");

        var response = await client.GetAsync("/api/FinancialSummary");

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var result = document.RootElement;

        Assert.Equal(0m, result.GetProperty("totalIncome").GetDecimal());
        Assert.Equal(0m, result.GetProperty("totalExpenses").GetDecimal());
        Assert.Equal(0m, result.GetProperty("balance").GetDecimal());
    }

    [Fact]
    public async Task GetSummary_WithIncomeAndExpenses_ReturnsCorrectTotals()
    {
        using var factory = new CustomWebApplicationFactory();
        using var client = factory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Test");

        using (var scope = factory.Services.CreateScope())
        {
            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var user = new User
            {
                Id = 1,
                FullName = "Integration Test User",
                Email = "integration@test.com",
                PasswordHash = "test-hash"
            };

            var incomeCategory = new Category
            {
                Id = 1,
                UserId = 1,
                Name = "Salary",
                Type = "Income"
            };

            var expenseCategory = new Category
            {
                Id = 2,
                UserId = 1,
                Name = "Food",
                Type = "Expense"
            };

            context.Users.Add(user);
            context.Categories.AddRange(incomeCategory, expenseCategory);

            context.Transactions.AddRange(
                new Transaction
                {
                    Id = 1,
                    UserId = 1,
                    CategoryId = 1,
                    Title = "Monthly Salary",
                    Amount = 5000m,
                    Type = "Income",
                    TransactionDate = DateTime.UtcNow
                },
                new Transaction
                {
                    Id = 2,
                    UserId = 1,
                    CategoryId = 2,
                    Title = "Groceries",
                    Amount = 1500m,
                    Type = "Expense",
                    TransactionDate = DateTime.UtcNow
                });

            await context.SaveChangesAsync();
        }

        var response = await client.GetAsync("/api/FinancialSummary");

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var result = document.RootElement;

        Assert.Equal(5000m, result.GetProperty("totalIncome").GetDecimal());
        Assert.Equal(1500m, result.GetProperty("totalExpenses").GetDecimal());
        Assert.Equal(3500m, result.GetProperty("balance").GetDecimal());
    }
}
