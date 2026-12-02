using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceTracker.API.DTOs
{
    public class CreateTransactionRequestDto
    {
        [Required]
        [StringLength(100, MinimumLength = 1)]
        [RegularExpression(@"^(?=.*\S).+$",
            ErrorMessage = "Transaction title cannot be empty or whitespace.")]
        public string Title { get; set; } = string.Empty;

        [Range(0.01, 999999999)]
        public decimal Amount { get; set; }

        [Required]
        [RegularExpression(
            "^(Income|Expense)$",
            ErrorMessage = "Transaction type must be Income or Expense."
        )]
        public string Type { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        [Range(typeof(DateTime), "0001-01-02", "9999-12-31")]
        public DateTime TransactionDate { get; set; }
    }
}