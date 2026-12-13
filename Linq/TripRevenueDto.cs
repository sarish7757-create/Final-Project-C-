namespace TripPlanner.Linq
{
    public class TripRevenueDto
    {

        public int TripId { get; set; }
        public string TripName { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int TotalPeople { get; set; }
        public decimal Revenue { get; set; }
    }
}
