using System.ComponentModel.DataAnnotations;

namespace TripPlanner.DTOs
{
    public class RegisterDto
    {

        [Required]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "ID must be exactly 9 digits")]
        public string Id { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).{8,}$",
        ErrorMessage = "Password must be at least 8 characters " +
            "and include an uppercase letter, " +
            "a lowercase letter, " +
            "a digit and a special character")]
        public string Password { get; set; } = string.Empty;

    }
}
