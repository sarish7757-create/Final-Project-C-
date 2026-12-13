namespace TripPlanner.Linq
{
    public class TopTripDto
    {
        public int TripId { get; set; }
        public string TripName { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int RegisteredCount { get; set; }
    }
}
