namespace TripPlanner.Linq
{
    public class UserHistoryDto
    {

        public int BookingId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int People { get; set; }
        public int TripId { get; set; }
        public string TripName { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime TripDate { get; set; }
        public decimal PricePerPerson { get; set; }
        public decimal TotalPrice { get; set; }
        public bool IsPast
        {
            get; set;
        }
        public string Status { get; set; } = string.Empty; // Active / Cancelled
        public DateTime? CancelledAt { get; set; }
    }
}
