using System.ComponentModel.DataAnnotations;

namespace TripPlanner.DTOs
{
    public class CreateTripDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Destination { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        [Range(0, 100000, ErrorMessage = "Price must be between 0 and 100000")]
        public decimal Price { get; set; }

        [Range(1, 500, ErrorMessage = "MaxPeople must be between 1 and 500")]
        public int MaxPeople { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public List<int> TagIds { get; set; } = new List<int>();
    }
}
