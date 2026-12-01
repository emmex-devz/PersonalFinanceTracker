
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceTracker.API.Controllers;
using PersonalFinanceTracker.Infrastructure.Data;
using PersonalFinanceTracker.API.DTOs;
using PersonalFinanceTracker.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace PersonalFinanceTracker.Tests.Controllers
{
    public class AuthControllerTests
    {
        [Fact]
        public async Task Register_WithValidDetails_ReturnsSuccess()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection()
                .Build();

            var controller = new AuthController(context, configuration);

            var request = new RegisterRequestDto
            {
                FullName = "Test User",
                Email = "test@example.com",
                Password = "Password123"
            };

            // Act
            var result = await controller.Register(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            var savedUser = await context.Users
                .FirstOrDefaultAsync(u => u.Email == "test@example.com");

            Assert.NotNull(savedUser);
            Assert.Equal("Test User", savedUser.FullName);

            var passwordHasher = new PasswordHasher<User>();

            var passwordResult = passwordHasher.VerifyHashedPassword(
                savedUser,
                savedUser.PasswordHash,
                "Password123"
            );

            Assert.NotEqual(
                PasswordVerificationResult.Failed,
                passwordResult
            );
        }


        [Fact]
        public async Task Register_WithExistingEmail_ReturnsBadRequest()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection()
                .Build();

            var controller = new AuthController(context, configuration);

            var firstRequest = new RegisterRequestDto
            {
                FullName = "Test User",
                Email = "test@example.com",
                Password = "Password123"
            };

            var secondRequest = new RegisterRequestDto
            {
                FullName = "Another User",
                Email = "test@example.com",
                Password = "Password456"
            };

            // Act
            await controller.Register(firstRequest);
            var result = await controller.Register(secondRequest);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }


        [Fact]
        public async Task Login_WithValidDetails_ReturnsAccessToken()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
            { "Jwt:Key", "PersonalFinanceTracker_SecretKey_2026_Secure!" },
            { "Jwt:Issuer", "PersonalFinanceTracker.API" },
            { "Jwt:Audience", "PersonalFinanceTracker.Client" },
            { "Jwt:ExpiryInMinutes", "60" }
                })
                .Build();

            var controller = new AuthController(context, configuration);

            var user = new User
            {
                FullName = "Test User",
                Email = "test@example.com"
            };

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                "Password123"
            );

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var request = new LoginRequestDto
            {
                Email = "test@example.com",
                Password = "Password123"
            };

            // Act
            var result = await controller.Login(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            var response = okResult.Value;

            var accessToken = response!.GetType()
                .GetProperty("accessToken")!
                .GetValue(response);

            Assert.NotNull(accessToken);
            Assert.NotEmpty(accessToken.ToString()!);
        }


        [Fact]
        public async Task Login_WithIncorrectPassword_ReturnsUnauthorized()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new ApplicationDbContext(options);

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
            { "Jwt:Key", "PersonalFinanceTracker_SecretKey_2026_Secure!" },
            { "Jwt:Issuer", "PersonalFinanceTracker.API" },
            { "Jwt:Audience", "PersonalFinanceTracker.Client" },
            { "Jwt:ExpiryInMinutes", "60" }
                })
                .Build();

            var controller = new AuthController(context, configuration);

            var user = new User
            {
                FullName = "Test User",
                Email = "test@example.com"
            };

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                "Password123"
            );

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var request = new LoginRequestDto
            {
                Email = "test@example.com",
                Password = "WrongPassword123"
            };

            // Act
            var result = await controller.Login(request);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }



    }
}
