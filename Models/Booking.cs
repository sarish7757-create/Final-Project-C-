
using TripPlanner.Models.Enums;

namespace TripPlanner.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public User User { get; set; } = null!; 
        public int TripId { get; set; }
        public Trip Trip { get; set; } = null!; 
        public int People { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
