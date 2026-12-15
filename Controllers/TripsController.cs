using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.DTOs;
using TripPlanner.Linq;
using TripPlanner.Models;
using TripPlanner.Models.Enums;

namespace TripPlanner.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripsController : ControllerBase
    {
        private readonly DataContext _db;

        public TripsController(DataContext db)
        {
            _db = db;
        }

        // GET: api/trips?destination=eilat&minPrice=100&sortBy=price&sortDir=asc&page=1&pageSize=10
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<TripPageDto> Get([FromQuery] TripQuery query)
        {
            //בדיקת תקינות על המחיר
            if (query.MinPrice.HasValue && query.MaxPrice.HasValue && query.MinPrice > query.MaxPrice)
                return BadRequest("MinPrice cannot be greater than MaxPrice");
            //בדיקת תקינות על תאריך
            if (query.FromDate.HasValue && query.ToDate.HasValue && query.FromDate > query.ToDate)
                return BadRequest("FromDate cannot be later than ToDate");

            // 2. Filtering (builds the query, nothing is sent to the DB yet)
            IQueryable<Trip> trips = _db.Trips.AsNoTracking();
            //אם היעד לא ריק
            if (!string.IsNullOrWhiteSpace(query.Destination))
            {
                var destination = query.Destination.Trim();
                trips = trips.Where(t => t.Destination.Contains(destination));
            }

            if (query.MinPrice.HasValue)
            {
                var minPrice = query.MinPrice.Value;
                trips = trips.Where(t => t.Price >= minPrice);
            }

            if (query.MaxPrice.HasValue)
            {
                var maxPrice = query.MaxPrice.Value;
                trips = trips.Where(t => t.Price <= maxPrice);
            }

            if (query.FromDate.HasValue)
            {
                var fromDate = query.FromDate.Value.Date;
                trips = trips.Where(t => t.Date >= fromDate);
            }

            if (query.ToDate.HasValue)
            {
                var toDateExclusive = query.ToDate.Value.Date.AddDays(1);
                trips = trips.Where(t => t.Date < toDateExclusive);
            }

            // 3. Count after filtering, before paging כמה טיולים
            int totalCount = trips.Count();

            // 4.האם יש סוג מיון
            bool descending = string.Equals(query.SortDir, "desc", StringComparison.OrdinalIgnoreCase);
            bool byPrice = string.Equals(query.SortBy, "price", StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<Trip> sorted = byPrice
                ? (descending ? trips.OrderByDescending(t => t.Price) : trips.OrderBy(t => t.Price))
                : (descending ? trips.OrderByDescending(t => t.Date) : trips.OrderBy(t => t.Date));
            //מיון משני לפי ID למקרה שוויון
            sorted = sorted.ThenBy(t => t.Id);

            // 5. Paging + projection to DTO, then run the query
            var items = sorted
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(t => new TripDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Destination = t.Destination,
                    Date = t.Date,
                    Price = t.Price,
                    MaxPeople = t.MaxPeople,
                    Description = t.Description,
                    ImageUrl = t.ImageUrl,
                    RegisteredCount = t.Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.People),
                    AvailableSeats = t.MaxPeople - t.Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.People),
                    IsPast = t.Date < DateTime.Today,
                    IsRegistrationClosed = t.Date < DateTime.Today.AddDays(Trip.RegistrationCloseDaysBefore + 1),
                    Tags = t.Tags.Select(g => g.Name).ToList()
                })
                .ToList();

            // 6. Build the response
            return new TripPageDto
            {
                Items = items,
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        // GET api/trips/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<TripDto> Get(int id)
        {
            var trip = _db.Trips.AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new TripDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Destination = t.Destination,
                    Date = t.Date,
                    Price = t.Price,
                    MaxPeople = t.MaxPeople,
                    Description = t.Description,
                    ImageUrl = t.ImageUrl,
                    RegisteredCount = t.Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.People),
                    AvailableSeats = t.MaxPeople - t.Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.People),
                    IsPast = t.Date < DateTime.Today,
                    IsRegistrationClosed = t.Date < DateTime.Today.AddDays(Trip.RegistrationCloseDaysBefore + 1),
                    Tags = t.Tags.Select(g => g.Name).ToList()
                })
                .FirstOrDefault();

            if (trip == null)
                return NotFound("Trip not found");

            return trip;
        }

        // GET api/trips/available
        [HttpGet("available")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<AvailableTripDto>> GetAvailable()
        {
            var openFrom = DateTime.Today.AddDays(Trip.RegistrationCloseDaysBefore + 1);

            return _db.Trips.AsNoTracking()
                .Where(t => t.Date >= openFrom)
                .Where(t => t.MaxPeople - t.Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.People) > 0)
                .OrderBy(t => t.Date)
                .ThenBy(t => t.Id)
                .Select(t => new AvailableTripDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Destination = t.Destination,
                    Date = t.Date,
                    Price = t.Price,
                    AvailableSeats = t.MaxPeople - t.Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.People)
                })
                .ToList();
        }
        //פונקציה הבודקת מנהל/משתמש
        private bool IsAdmin(string userId)
        {
            return _db.Users.Any(u => u.Id == userId && u.Role == UserRole.Admin);
        }

        // GET api/trips/5/participants?userId=000000018
        [HttpGet("{id}/participants")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<TripParticipantDto>> GetParticipants(int id, [FromQuery] string userId)
        {
            if (!IsAdmin(userId))
                return StatusCode(403, "Only admin can view trip participants");

            var trip = _db.Trips.AsNoTracking()
                .Include(t => t.Bookings)
                    .ThenInclude(b => b.User)
                .FirstOrDefault(t => t.Id == id);

            if (trip == null)
                return NotFound("Trip not found");

            return trip.Bookings
                .Where(b => b.Status == BookingStatus.Active)
                .OrderBy(b => b.CreatedAt)
                .Select(b => new TripParticipantDto
                {
                    BookingId = b.Id,
                    UserId = b.UserId,
                    UserName = b.User.Name,
                    People = b.People,
                    CreatedAt = b.CreatedAt
                })
                .ToList();
        }


        // POST api/trips?userId=000000018
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public ActionResult<TripDto> Post([FromQuery] string userId, [FromBody] CreateTripDto newTrip)
        {
            if (!IsAdmin(userId))
                return StatusCode(403, "Only admin can add trips");

            if (newTrip.Date < DateTime.Today)
                return BadRequest("Trip date cannot be in the past");

            //מורידה מזהים כפולים
            var tagIds = newTrip.TagIds.Distinct().ToList();
            //שולפת מהמסד את התגיות שהמזהה שלהן נמצא ברשימה
            var tags = _db.Tags.Where(g => tagIds.Contains(g.Id)).ToList();

            //משווה כמה תגיות נמצאו מול כמה נשלחו
            if (tags.Count != tagIds.Count)
                return BadRequest("One or more tags do not exist");

            var trip = new Trip
            {
                Name = newTrip.Name,
                Destination = newTrip.Destination,
                Date = newTrip.Date,
                Price = newTrip.Price,
                MaxPeople = newTrip.MaxPeople,
                Description = newTrip.Description,
                ImageUrl = newTrip.ImageUrl,
                Tags = tags
            };

            _db.Trips.Add(trip);
            _db.SaveChanges();

            var result = new TripDto
            {
                Id = trip.Id,
                Name = trip.Name,
                Destination = trip.Destination,
                Date = trip.Date,
                Price = trip.Price,
                MaxPeople = trip.MaxPeople,
                Description = trip.Description,
                ImageUrl = trip.ImageUrl,
                RegisteredCount = 0,
                AvailableSeats = trip.MaxPeople,
                IsPast = false,
                IsRegistrationClosed = trip.IsRegistrationClosed,
                Tags = tags.Select(g => g.Name).ToList()
            };
            return StatusCode(201, result);
        }

        // PUT api/trips/5?userId=000000018
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult Put(int id, [FromQuery] string userId, [FromBody] CreateTripDto updatedTrip)
        {
            if (!IsAdmin(userId))
                return StatusCode(403, "Only admin can update trips");

            if (updatedTrip.Date < DateTime.Today)
                return BadRequest("Trip date cannot be in the past");

            var trip = _db.Trips
                .Include(t => t.Tags)
                .FirstOrDefault(t => t.Id == id);

            if (trip == null)
                return NotFound("Trip not found");

            if (_db.Bookings.Any(b => b.TripId == id))
                return Conflict("Cannot update a trip that has bookings");


            var tagIds = updatedTrip.TagIds.Distinct().ToList();
            var tags = _db.Tags.Where(g => tagIds.Contains(g.Id)).ToList();

            if (tags.Count != tagIds.Count)
                return BadRequest("One or more tags do not exist");

            trip.Name = updatedTrip.Name;
            trip.Destination = updatedTrip.Destination;
            trip.Date = updatedTrip.Date;
            trip.Price = updatedTrip.Price;
            trip.MaxPeople = updatedTrip.MaxPeople;
            trip.Description = updatedTrip.Description;
            trip.ImageUrl = updatedTrip.ImageUrl;

            trip.Tags.Clear();
            foreach (var tag in tags)
                trip.Tags.Add(tag);

            _db.SaveChanges();
            return NoContent();
        }

        // DELETE api/<TripsController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult Delete(int id, [FromQuery] string userId)
        {
            if (!IsAdmin(userId))
                return StatusCode(403, "Only admin can delete trips");

            var trip = _db.Trips.FirstOrDefault(t => t.Id == id);
            if (trip == null)
                return NotFound("Trip not found");

            if (_db.Bookings.Any(b => b.TripId == id) )
                return Conflict("Cannot delete a trip that has bookings");

            _db.Trips.Remove(trip);
            _db.SaveChanges();
            return NoContent();
        }
    }
}
