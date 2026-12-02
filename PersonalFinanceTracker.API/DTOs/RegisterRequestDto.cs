using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceTracker.API.DTOs
{
    public class RegisterRequestDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        [RegularExpression(@"^(?=.*\S).+$",
            ErrorMessage = "Full name cannot be empty or whitespace.")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        [MaxLength(128)]
        public string Password { get; set; } = string.Empty;
    }
}