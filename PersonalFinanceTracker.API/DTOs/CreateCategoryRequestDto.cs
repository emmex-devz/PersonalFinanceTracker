using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceTracker.API.DTOs
{
    public class CreateCategoryRequestDto
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        [RegularExpression(@"^(?=.*\S).+$",
            ErrorMessage = "Category name cannot be empty or whitespace.")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [RegularExpression(
            "^(Income|Expense)$",
            ErrorMessage = "Category type must be Income or Expense."
        )]
        public string Type { get; set; } = string.Empty;
    }
}