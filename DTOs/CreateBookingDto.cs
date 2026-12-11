using System.ComponentModel.DataAnnotations;

namespace TripPlanner.DTOs
{
    public class CreateBookingDto
    {
        [Required]
        [RegularExpression(@"^\d{9}$", ErrorMessage = "UserId must be exactly 9 digits")]
        public string UserId { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "TripId must be a positive number")]
        public int TripId { get; set; }

        [Range(1, 10, ErrorMessage = "People must be between 1 and 10")]
        public int People { get; set; }
    }
}
