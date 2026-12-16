namespace TripPlanner.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int People { get; set; }
        public DateTime CreatedAt { get; set; }

        public int TripId { get; set; }
        public string TripName { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime TripDate { get; set; }
        public decimal PricePerPerson { get; set; }

        public decimal TotalPrice => People * PricePerPerson;
    }
}
