namespace TripPlanner.Linq
{
    public class DestinationStatsDto
    {
        public string Destination { get; set; } = string.Empty;
        public int BookingsCount { get; set; }
        public int TotalPeople { get; set; }
    }
}
