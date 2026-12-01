
namespace PersonalFinanceTracker.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relationship with User
        public User? User { get; set; }

        // A category can have multiple transactions
        public ICollection<Transaction> Transactions { get; set; }
            = new List<Transaction>();
    }
}



