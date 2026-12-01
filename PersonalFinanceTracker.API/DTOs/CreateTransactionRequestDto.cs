
using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceTracker.API.DTOs
{
    public class CreateTransactionRequestDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 999999999)]
        public decimal Amount { get; set; }

        [Required]
        [RegularExpression(
            "^(Income|Expense)$",
            ErrorMessage = "Transaction type must be Income or Expense."
        )]
        public string Type { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }
    }
}
