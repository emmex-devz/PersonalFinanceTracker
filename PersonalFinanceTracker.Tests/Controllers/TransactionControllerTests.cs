
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceTracker.API.Controllers;
using PersonalFinanceTracker.Infrastructure.Data;
using PersonalFinanceTracker.API.DTOs;
using PersonalFinanceTracker.Domain.Entities;
using System.Security.Claims;
using Xunit;

namespace PersonalFinanceTracker.Tests.Controllers
{
    public class TransactionControllerTests
    {
        [Fact]
        public async Task CreateTransaction_WithValidDetails_ReturnsCreated()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var user = new User
            {
                Id = 1,
                FullName = "Test User",
                Email = "test@example.com"
            };

            var category = new Category
            {
                Id = 1,
                UserId = 1,
                Name = "Food",
                Type = "Expense"
            };

            context.Users.Add(user);
            context.Categories.Add(category);

            await context.SaveChangesAsync();

            var controller = new TransactionController(context);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "1")
            };

            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = principal
                }
            };

            var request = new CreateTransactionRequestDto
            {
                Title = "Bought groceries",
                Amount = 15000,
                Type = "Expense",
                Description = "Weekly food shopping",
                CategoryId = 1,
                TransactionDate = DateTime.UtcNow
            };

            // Act
            var result = await controller.CreateTransaction(request);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);

            Assert.Equal(201, createdResult.StatusCode);
            Assert.Equal(
                nameof(TransactionController.GetTransactions),
                createdResult.ActionName
            );

            Assert.NotNull(createdResult.Value);

            var responseType = createdResult.Value.GetType();

            var transactionProperty = responseType.GetProperty("transaction");

            Assert.NotNull(transactionProperty);

            var responseTransaction = transactionProperty!.GetValue(
                createdResult.Value
            );

            Assert.NotNull(responseTransaction);

            var transactionType = responseTransaction.GetType();

            Assert.Equal(
                1,
                transactionType.GetProperty("Id")!.GetValue(responseTransaction)
            );

            Assert.Equal(
                "Bought groceries",
                transactionType.GetProperty("Title")!.GetValue(responseTransaction)
            );

            Assert.Equal(
                15000m,
                transactionType.GetProperty("Amount")!.GetValue(responseTransaction)
            );

            Assert.Equal(
                "Expense",
                transactionType.GetProperty("Type")!.GetValue(responseTransaction)
            );

            Assert.Equal(
                "Food",
                transactionType.GetProperty("CategoryName")!.GetValue(responseTransaction)
            );

            // Ensure the response does not expose navigation properties.
            Assert.Null(transactionType.GetProperty("Category"));
            Assert.Null(transactionType.GetProperty("User"));

            var savedTransaction = await context.Transactions
                .FirstOrDefaultAsync();

            Assert.NotNull(savedTransaction);
            Assert.Equal("Bought groceries", savedTransaction.Title);
            Assert.Equal(15000, savedTransaction.Amount);
            Assert.Equal("Expense", savedTransaction.Type);
            Assert.Equal(1, savedTransaction.UserId);
            Assert.Equal(1, savedTransaction.CategoryId);
        }


        [Fact]
        public async Task CreateTransaction_WithAnotherUsersCategory_ReturnsBadRequest()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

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

            context.Categories.Add(new Category
            {
                Id = 1,
                UserId = 1,
                Name = "Food",
                Type = "Expense"
            });

            await context.SaveChangesAsync();

            var controller = new TransactionController(context);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "2")
            };

            var identity = new ClaimsIdentity(claims);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            };

            var request = new CreateTransactionRequestDto
            {
                Title = "Bought groceries",
                Amount = 15000,
                Type = "Expense",
                CategoryId = 1,
                TransactionDate = DateTime.UtcNow
            };

            // Act
            var result = await controller.CreateTransaction(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Empty(await context.Transactions.ToListAsync());
        }


        [Fact]
        public async Task UpdateTransaction_WithValidDetails_ReturnsSuccess()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            context.Users.Add(new User
            {
                Id = 1,
                FullName = "Test User",
                Email = "test@example.com"
            });

            context.Categories.Add(new Category
            {
                Id = 1,
                UserId = 1,
                Name = "Food",
                Type = "Expense"
            });

            var transaction = new Transaction
            {
                Id = 1,
                UserId = 1,
                CategoryId = 1,
                Title = "Old groceries",
                Amount = 10000,
                Type = "Expense",
                TransactionDate = DateTime.UtcNow
            };

            context.Transactions.Add(transaction);
            await context.SaveChangesAsync();

            var controller = new TransactionController(context);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "1")
            };

            var identity = new ClaimsIdentity(claims);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            };

            var request = new UpdateTransactionRequestDto
            {
                Title = "Updated groceries",
                Amount = 18000,
                Type = "Expense",
                CategoryId = 1,
                TransactionDate = DateTime.UtcNow
            };

            // Act
            var result = await controller.UpdateTransaction(1, request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            var updatedTransaction = await context.Transactions
                .FirstOrDefaultAsync(t => t.Id == 1);

            Assert.NotNull(updatedTransaction);
            Assert.Equal("Updated groceries", updatedTransaction.Title);
            Assert.Equal(18000, updatedTransaction.Amount);
        }


        [Fact]
        public async Task DeleteTransaction_WithValidId_ReturnsSuccess()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            context.Users.Add(new User
            {
                Id = 1,
                FullName = "Test User",
                Email = "test@example.com"
            });

            var category = new Category
            {
                Id = 1,
                UserId = 1,
                Name = "Food",
                Type = "Expense"
            };

            var transaction = new Transaction
            {
                Id = 1,
                UserId = 1,
                CategoryId = 1,
                Title = "Bought groceries",
                Amount = 15000,
                Type = "Expense",
                TransactionDate = DateTime.UtcNow
            };

            context.Categories.Add(category);
            context.Transactions.Add(transaction);

            await context.SaveChangesAsync();

            var controller = new TransactionController(context);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "1")
            };

            var identity = new ClaimsIdentity(claims);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            };

            // Act
            var result = await controller.DeleteTransaction(1);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            var deletedTransaction = await context.Transactions
                .FirstOrDefaultAsync(t => t.Id == 1);

            Assert.Null(deletedTransaction);
        }


        [Fact]
        public async Task DeleteTransaction_BelongingToAnotherUser_ReturnsNotFound()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            context.Users.AddRange(
                new User
                {
                    Id = 1,
                    FullName = "User One",
                    Email = "userone@example.com"
                },
                new User
                {
                    Id = 2,
                    FullName = "User Two",
                    Email = "usertwo@example.com"
                }
            );

            context.Categories.Add(new Category
            {
                Id = 1,
                UserId = 1,
                Name = "Food",
                Type = "Expense"
            });

            context.Transactions.Add(new Transaction
            {
                Id = 1,
                UserId = 1,
                CategoryId = 1,
                Title = "Bought groceries",
                Amount = 15000,
                Type = "Expense",
                TransactionDate = DateTime.UtcNow
            });

            await context.SaveChangesAsync();

            var controller = new TransactionController(context);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "2")
            };

            var identity = new ClaimsIdentity(claims);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            };

            // Act
            var result = await controller.DeleteTransaction(1);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);

            var transaction = await context.Transactions
                .FirstOrDefaultAsync(t => t.Id == 1);

            Assert.NotNull(transaction);
        }


        [Fact]
        public async Task CreateTransaction_WithMismatchedCategoryType_ReturnsBadRequest()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            context.Users.Add(new User
            {
                Id = 1,
                FullName = "Test User",
                Email = "test@example.com"
            });

            context.Categories.Add(new Category
            {
                Id = 1,
                UserId = 1,
                Name = "Salary",
                Type = "Income"
            });

            await context.SaveChangesAsync();

            var controller = new TransactionController(context);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "1")
            };

            var identity = new ClaimsIdentity(claims);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            };

            var request = new CreateTransactionRequestDto
            {
                Title = "Bought groceries",
                Amount = 15000,
                Type = "Expense",
                CategoryId = 1,
                TransactionDate = DateTime.UtcNow
            };

            // Act
            var result = await controller.CreateTransaction(request);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            Assert.Empty(context.Transactions);
        }


        [Fact]
        public async Task GetTransactions_WithPageSizeTwo_ReturnsOnlyTwoTransactions()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            context.Users.Add(new User
            {
                Id = 1,
                FullName = "Test User",
                Email = "test@example.com"
            });

            context.Categories.Add(new Category
            {
                Id = 1,
                UserId = 1,
                Name = "Food",
                Type = "Expense"
            });

            context.Transactions.AddRange(
                new Transaction
                {
                    Id = 1,
                    UserId = 1,
                    CategoryId = 1,
                    Title = "Transaction One",
                    Amount = 5000,
                    Type = "Expense",
                    TransactionDate = new DateTime(2026, 11, 25)
                },
                new Transaction
                {
                    Id = 2,
                    UserId = 1,
                    CategoryId = 1,
                    Title = "Transaction Two",
                    Amount = 7000,
                    Type = "Expense",
                    TransactionDate = new DateTime(2026, 11, 26)
                },
                new Transaction
                {
                    Id = 3,
                    UserId = 1,
                    CategoryId = 1,
                    Title = "Transaction Three",
                    Amount = 9000,
                    Type = "Expense",
                    TransactionDate = new DateTime(2026, 11, 27)
                }
            );

            await context.SaveChangesAsync();

            var controller = new TransactionController(context);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "1")
            };

            var identity = new ClaimsIdentity(claims);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            };

            // Act
            var result = await controller.GetTransactions(page: 1, pageSize: 2);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            var response = okResult.Value!;
            var responseType = response.GetType();

            var transactions = responseType
                .GetProperty("transactions")!
                .GetValue(response) as System.Collections.IEnumerable;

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
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            context.Users.Add(new User
            {
                Id = 1,
                FullName = "Test User",
                Email = "test@example.com"
            });

            context.Categories.AddRange(
                new Category
                {
                    Id = 1,
                    UserId = 1,
                    Name = "Food",
                    Type = "Expense"
                },
                new Category
                {
                    Id = 2,
                    UserId = 1,
                    Name = "Salary",
                    Type = "Income"
                }
            );

            context.Transactions.AddRange(
                new Transaction
                {
                    Id = 1,
                    UserId = 1,
                    CategoryId = 1,
                    Title = "Bought groceries",
                    Amount = 15000,
                    Type = "Expense",
                    TransactionDate = DateTime.UtcNow
                },
                new Transaction
                {
                    Id = 2,
                    UserId = 1,
                    CategoryId = 2,
                    Title = "Monthly salary",
                    Amount = 250000,
                    Type = "Income",
                    TransactionDate = DateTime.UtcNow
                }
            );

            await context.SaveChangesAsync();

            var controller = new TransactionController(context);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "1")
            };

            var identity = new ClaimsIdentity(claims);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            };

            // Act
            var result = await controller.GetTransactions(
                page: 1,
                pageSize: 10,
                type: "Income"
            );

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            var response = okResult.Value!;
            var responseType = response.GetType();

            var transactions = responseType
                .GetProperty("transactions")!
                .GetValue(response) as System.Collections.IEnumerable;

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
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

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
                    Name = "Food",
                    Type = "Expense"
                },
                new Category
                {
                    Id = 2,
                    UserId = 2,
                    Name = "Transport",
                    Type = "Expense"
                }
            );

            context.Transactions.Add(new Transaction
            {
                Id = 1,
                UserId = 1,
                CategoryId = 1,
                Title = "Original groceries",
                Amount = 15000,
                Type = "Expense",
                TransactionDate = new DateTime(2026, 11, 20)
            });

            await context.SaveChangesAsync();

            var controller = new TransactionController(context);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "2")
            };

            var identity = new ClaimsIdentity(claims);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext
                {
                    User = new ClaimsPrincipal(identity)
                }
            };

            var request = new UpdateTransactionRequestDto
            {
                Title = "Attempted modification",
                Amount = 500000,
                Type = "Expense",
                CategoryId = 2,
                TransactionDate = new DateTime(2026, 11, 25)
            };

            // Act
            var result = await controller.UpdateTransaction(1, request);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);

            var originalTransaction = await context.Transactions
                .FirstOrDefaultAsync(t => t.Id == 1);

            Assert.NotNull(originalTransaction);
            Assert.Equal("Original groceries", originalTransaction.Title);
            Assert.Equal(15000, originalTransaction.Amount);
            Assert.Equal(1, originalTransaction.UserId);
        }
    }
}
