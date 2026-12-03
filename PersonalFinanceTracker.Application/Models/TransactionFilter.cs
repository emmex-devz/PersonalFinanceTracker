
namespace PersonalFinanceTracker.Application.Models
{
    public class TransactionFilter
    {
        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string? Type { get; set; }

        public int? CategoryId { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}
