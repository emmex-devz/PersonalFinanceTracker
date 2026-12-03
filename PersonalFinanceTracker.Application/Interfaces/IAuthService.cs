
using PersonalFinanceTracker.Application.Models;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Application.Interfaces
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(
            string fullName,
            string email,
            string password);

        Task<AuthLoginResult?> LoginAsync(
            string email,
            string password);
    }
}
