using System.ComponentModel.DataAnnotations;
using TripPlanner.Models.Enums;

namespace TripPlanner.Models
{
    public class User
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!; 
        public string PasswordHash { get; set; } = null!; 
        public UserRole Role { get; set; } = UserRole.User; 
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
