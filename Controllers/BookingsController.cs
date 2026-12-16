using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.DTOs;
using TripPlanner.Models;
using TripPlanner.Models.Enums;


namespace TripPlanner.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private const int CancelDaysBefore = 3;
        private readonly DataContext _db;

        public BookingsController(DataContext db)
        {
            _db = db;
        }
        // GET: api/bookings                  
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<BookingDto>> Get([FromQuery] string userId)
        {
            var user = _db.Users.AsNoTracking().FirstOrDefault(u => u.Id == userId);
            if (user == null)
                return NotFound("User not found");

            var query = _db.Bookings.AsNoTracking().Where(b => b.Status == BookingStatus.Active);

            //סינון שאילתה לפי משתמש
            if (user.Role != UserRole.Admin)
                query = query.Where(b => b.UserId == userId);

            var bookings = query
                .OrderBy(b => b.Trip.Date)
                .Select(b => new BookingDto
                {
                    Id = b.Id,
                    UserId = b.UserId,
                    People = b.People,
                    CreatedAt = b.CreatedAt,
                    TripId = b.TripId,
                    TripName = b.Trip.Name,
                    Destination = b.Trip.Destination,
                    TripDate = b.Trip.Date,
                    PricePerPerson = b.Trip.Price
                })
                .ToList();

            return bookings;
        }

        // GET api/bookings/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<BookingDto> Get(int id)
        {
            var booking = _db.Bookings.AsNoTracking()
                .Where(b => b.Id == id)
                .Select(b => new BookingDto
                {
                    Id = b.Id,
                    UserId = b.UserId,
                    People = b.People,
                    CreatedAt = b.CreatedAt,
                    TripId = b.TripId,
                    TripName = b.Trip.Name,
                    Destination = b.Trip.Destination,
                    TripDate = b.Trip.Date,
                    PricePerPerson = b.Trip.Price
                })
                .FirstOrDefault();

            if (booking == null)
                return NotFound("Booking not found");

            return booking;
        }

        // POST api/<BookingsController>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public ActionResult<BookingDto> Post([FromBody] CreateBookingDto newBooking)
        {
            //טרנזקציה
            using var transaction = _db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);

            if (!_db.Users.Any(u => u.Id == newBooking.UserId))
                return NotFound("User not found");

            //לוקח מטבלת הטיולים את כל הרשומים לאותו הטיול
            var trip = _db.Trips
                .Include(t => t.Bookings)
                .FirstOrDefault(t => t.Id == newBooking.TripId);

            if (trip == null)
                return NotFound("Trip not found");

            if (trip.IsRegistrationClosed)
                return BadRequest("Registration for this trip is closed");

            if (trip.Bookings.Any(b => b.UserId == newBooking.UserId && b.Status == BookingStatus.Active))
                return Conflict("User is already registered to this trip");

            if (newBooking.People > trip.AvailableSeats)
                return Conflict($"Not enough available seats. Available seats: {trip.AvailableSeats}");

            var booking = new Booking
            {
                UserId = newBooking.UserId,
                TripId = newBooking.TripId,
                People = newBooking.People,
                CreatedAt = DateTime.Now
            };

            _db.Bookings.Add(booking);
            _db.SaveChanges();
            transaction.Commit();

            var result = new BookingDto
            {
                Id = booking.Id,
                UserId = booking.UserId,
                People = booking.People,
                CreatedAt = booking.CreatedAt,
                TripId = trip.Id,
                TripName = trip.Name,
                Destination = trip.Destination,
                TripDate = trip.Date,
                PricePerPerson = trip.Price
            };
            return StatusCode(201, result);
        }

        // DELETE api/<BookingsController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id, [FromQuery] string userId)
        {
            var booking = _db.Bookings
                .Include(b => b.Trip)
                .FirstOrDefault(b => b.Id == id);

            if (booking == null)
                return NotFound("Booking not found");

            if (booking.UserId != userId)
                return StatusCode(403, "You can cancel only your own bookings");

            if (booking.Status == BookingStatus.Cancelled)
                return BadRequest("Booking is already cancelled");

            if (booking.Trip.Date < DateTime.Today.AddDays(CancelDaysBefore))
                return BadRequest($"Bookings can be cancelled only up to {CancelDaysBefore} days before the trip");

            //ביטול רך - ההזמנה נשארת להיסטוריה
            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAt = DateTime.Now;
            _db.SaveChanges();
            return NoContent();
        }
    }
}
