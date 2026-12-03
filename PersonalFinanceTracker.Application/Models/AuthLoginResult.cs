
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Application.Models
{
    public class AuthLoginResult
    {
        public User User { get; set; } = null!;

        public string AccessToken { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }
    }
}
