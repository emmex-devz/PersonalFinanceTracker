
using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceTracker.API.DTOs
{
    public class CreateCategoryRequestDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [RegularExpression(
            "^(Income|Expense)$",
            ErrorMessage = "Category type must be Income or Expense."
        )]
        public string Type { get; set; } = string.Empty;
    }
}

