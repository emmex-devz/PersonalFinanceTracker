
namespace PersonalFinanceTracker.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // A user can have multiple categories
        public ICollection<Category> Categories { get; set; }
            = new List<Category>();

        // A user can have multiple transactions
        public ICollection<Transaction> Transactions { get; set; }
            = new List<Transaction>();
    }
}

