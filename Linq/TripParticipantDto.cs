namespace TripPlanner.Linq
{ 
    //רשימת המשתתפות בטיול
    public class TripParticipantDto
    {
        public int BookingId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public int People { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
