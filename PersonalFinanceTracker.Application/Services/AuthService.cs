
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Application.Models;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private readonly IPasswordService _passwordService;
        private readonly ITokenGenerator _tokenGenerator;

        public AuthService(
            IAuthRepository repository,
            IPasswordService passwordService,
            ITokenGenerator tokenGenerator)
        {
            _repository = repository;
            _passwordService = passwordService;
            _tokenGenerator = tokenGenerator;
        }

        public async Task<User?> RegisterAsync(
            string fullName,
            string email,
            string password)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name is required.");

            if (fullName.Trim().Length < 2 ||
                fullName.Trim().Length > 100)
                throw new ArgumentException(
                    "Full name must be between 2 and 100 characters.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            if (email.Trim().Length > 254)
                throw new ArgumentException("Email is too long.");

            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < 8 || password.Length > 128)
                throw new ArgumentException(
                    "Password must be between 8 and 128 characters.");

            var normalizedEmail = email.Trim().ToLowerInvariant();

            var existingUser = await _repository.GetByEmailAsync(
                normalizedEmail);

            if (existingUser != null)
                return null;

            var user = new User
            {
                FullName = fullName.Trim(),
                Email = normalizedEmail
            };

            user.PasswordHash = _passwordService.HashPassword(
                user,
                password);

            var created = await _repository.CreateUserAsync(user);

            return created ? user : null;
        }

        public async Task<AuthLoginResult?> LoginAsync(
            string email,
            string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(password))
                return null;

            var normalizedEmail = email.Trim().ToLowerInvariant();

            var user = await _repository.GetByEmailAsync(
                normalizedEmail);

            if (user == null)
                return null;

            var passwordResult = _passwordService.VerifyPassword(
                user,
                password);

            if (passwordResult == PasswordVerificationStatus.Failed)
                return null;

            if (passwordResult ==
                PasswordVerificationStatus.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordService.HashPassword(
                    user,
                    password);

                await _repository.SaveChangesAsync();
            }

            var token = _tokenGenerator.GenerateToken(user);

            return new AuthLoginResult
            {
                User = user,
                AccessToken = token.AccessToken,
                ExpiresAt = token.ExpiresAt
            };
        }
    }
}
