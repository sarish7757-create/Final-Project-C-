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
        // לפי דרישות הפרויקט: לפחות 8 תווים, אות אחת באנגלית וספרה אחת
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).{8,}$",
        ErrorMessage = "Password must be at least 8 characters " +
            "and include at least one English letter and one digit")]
        public string Password { get; set; } = string.Empty;

    }
}
