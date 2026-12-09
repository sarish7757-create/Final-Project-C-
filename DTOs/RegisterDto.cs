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
        [MinLength(4)]
        public string Password { get; set; } = string.Empty;

    }
}
