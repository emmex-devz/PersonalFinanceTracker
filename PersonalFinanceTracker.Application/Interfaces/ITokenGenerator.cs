
using PersonalFinanceTracker.Application.Models;
using PersonalFinanceTracker.Domain.Entities;

namespace PersonalFinanceTracker.Application.Interfaces
{
    public interface ITokenGenerator
    {
        TokenResult GenerateToken(User user);
    }
}
