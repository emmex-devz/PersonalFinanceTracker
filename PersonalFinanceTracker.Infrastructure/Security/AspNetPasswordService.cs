
using Microsoft.AspNetCore.Identity;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Application.Models;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Infrastructure.Security
{
    public class AspNetPasswordService : IPasswordService
    {
        private readonly PasswordHasher<User> _passwordHasher = new();

        public string HashPassword(User user, string password)
        {
            return _passwordHasher.HashPassword(user, password);
        }

        public PasswordVerificationStatus VerifyPassword(
            User user,
            string password)
        {
            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                password);

            return result switch
            {
                Microsoft.AspNetCore.Identity.PasswordVerificationResult.Success =>
                    PasswordVerificationStatus.Success,

                Microsoft.AspNetCore.Identity.PasswordVerificationResult.SuccessRehashNeeded =>
                    PasswordVerificationStatus.SuccessRehashNeeded,

                _ => PasswordVerificationStatus.Failed
            };
        }
    }
}
