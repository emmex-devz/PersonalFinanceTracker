
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceTracker.API.Controllers;
using PersonalFinanceTracker.API.DTOs;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Application.Services;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Infrastructure.Data;
using PersonalFinanceTracker.Infrastructure.Repositories;
using PersonalFinanceTracker.Infrastructure.Security;
using Xunit;

namespace PersonalFinanceTracker.Tests.Controllers
{
    public class AuthControllerTests
    {
        private static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private static AuthController CreateController(
            ApplicationDbContext context)
        {
            IAuthRepository repository = new AuthRepository(context);

            IPasswordService passwordService =
                new AspNetPasswordService();

            var settings = new JwtSettings
            {
                Key = "PersonalFinanceTracker_SecretKey_2026_Secure!",
                Issuer = "PersonalFinanceTracker.API",
                Audience = "PersonalFinanceTracker.Client",
                ExpiryInMinutes = 60
            };

            ITokenGenerator tokenGenerator =
                new JwtTokenGenerator(settings);

            IAuthService authService = new AuthService(
                repository,
                passwordService,
                tokenGenerator);

            return new AuthController(authService);
        }

        [Fact]
        public async Task Register_WithValidDetails_ReturnsCreated()
        {
            using var context = CreateContext();
            var controller = CreateController(context);

            var request = new RegisterRequestDto
            {
                FullName = "Test User",
                Email = "test@example.com",
                Password = "Password123"
            };

            var result = await controller.Register(request);

            var createdResult = Assert.IsType<CreatedAtActionResult>(
                result);

            Assert.Equal(201, createdResult.StatusCode);
            Assert.Equal("GetProfile", createdResult.ActionName);
            Assert.Equal("Profile", createdResult.ControllerName);

            var savedUser = await context.Users
                .FirstOrDefaultAsync(u => u.Email == "test@example.com");

            Assert.NotNull(savedUser);
            Assert.Equal("Test User", savedUser.FullName);

            var passwordHasher = new PasswordHasher<User>();

            var passwordResult = passwordHasher.VerifyHashedPassword(
                savedUser,
                savedUser.PasswordHash,
                "Password123");

            Assert.NotEqual(
                PasswordVerificationResult.Failed,
                passwordResult);
        }

        [Fact]
        public async Task Register_WithExistingEmail_ReturnsConflict()
        {
            using var context = CreateContext();
            var controller = CreateController(context);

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

            await controller.Register(firstRequest);

            var result = await controller.Register(secondRequest);

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task Register_TrimsFullNameAndNormalizesEmail()
        {
            using var context = CreateContext();
            var controller = CreateController(context);

            var request = new RegisterRequestDto
            {
                FullName = "  Test User  ",
                Email = "  TEST@EXAMPLE.COM  ",
                Password = "Password123"
            };

            await controller.Register(request);

            var savedUser = await context.Users.SingleAsync();

            Assert.Equal("Test User", savedUser.FullName);
            Assert.Equal("test@example.com", savedUser.Email);
        }

        [Fact]
        public async Task Login_WithValidDetails_ReturnsAccessToken()
        {
            using var context = CreateContext();
            var controller = CreateController(context);

            var user = new User
            {
                FullName = "Test User",
                Email = "test@example.com"
            };

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                "Password123");

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var request = new LoginRequestDto
            {
                Email = "test@example.com",
                Password = "Password123"
            };

            var result = await controller.Login(request);

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);

            var accessToken = okResult.Value!
                .GetType()
                .GetProperty("accessToken")!
                .GetValue(okResult.Value);

            Assert.NotNull(accessToken);
            Assert.NotEmpty(accessToken.ToString()!);
        }

        [Fact]
        public async Task Login_WithIncorrectPassword_ReturnsUnauthorized()
        {
            using var context = CreateContext();
            var controller = CreateController(context);

            var user = new User
            {
                FullName = "Test User",
                Email = "test@example.com"
            };

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                "Password123");

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var request = new LoginRequestDto
            {
                Email = "test@example.com",
                Password = "WrongPassword123"
            };

            var result = await controller.Login(request);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task Login_WithUnknownEmail_ReturnsUnauthorized()
        {
            using var context = CreateContext();
            var controller = CreateController(context);

            var request = new LoginRequestDto
            {
                Email = "unknown@example.com",
                Password = "Password123"
            };

            var result = await controller.Login(request);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task Login_WithMixedCaseEmail_ReturnsAccessToken()
        {
            using var context = CreateContext();
            var controller = CreateController(context);

            var user = new User
            {
                FullName = "Test User",
                Email = "test@example.com"
            };

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                "Password123");

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var request = new LoginRequestDto
            {
                Email = "  TEST@EXAMPLE.COM  ",
                Password = "Password123"
            };

            var result = await controller.Login(request);

            Assert.IsType<OkObjectResult>(result);
        }
    }
}
