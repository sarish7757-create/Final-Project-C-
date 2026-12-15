
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TripPlanner.Models.Enums;

namespace TripPlanner.Models
{
    public class Trip
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Destination { get; set; } = null!;
        public DateTime Date { get; set; }
        public decimal Price { get; set; }
        public int MaxPeople { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>(); 
        public ICollection<Tag> Tags { get; set; } = new List<Tag>(); // many-to-many
        [NotMapped] // computed, not stored in DB
        public bool IsPast => Date < DateTime.Today;
        public const int RegistrationCloseDaysBefore = 2;
        [NotMapped]
        public bool IsRegistrationClosed => Date < DateTime.Today.AddDays(RegistrationCloseDaysBefore+1);
        [NotMapped]
        public int RegisteredCount => Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.People);
        [NotMapped]
        public int AvailableSeats => MaxPeople - RegisteredCount;
        

    }
}
