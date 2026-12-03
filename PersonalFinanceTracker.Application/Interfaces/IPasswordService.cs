
using PersonalFinanceTracker.Application.Models;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Application.Interfaces
{
    public interface IPasswordService
    {
        string HashPassword(User user, string password);

        PasswordVerificationStatus VerifyPassword(
            User user,
            string password);
    }
}
