using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.DTOs;
using TripPlanner.Models;
using TripPlanner.Models.Enums;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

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

        // GET: api/<TripsController>
        [HttpGet]
        public IEnumerable<TripDto> Get()
        {
            return _db.Trips.AsNoTracking()
                .OrderBy(t => t.Date)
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
                    RegisteredCount = t.Bookings.Sum(b => b.People),
                    AvailableSeats = t.MaxPeople - t.Bookings.Sum(b => b.People),
                    IsPast = t.Date < DateTime.Today,
                    Tags = t.Tags.Select(g => g.Name).ToList()
                })
                .ToList();
        }

        // GET api/trips/5
        [HttpGet("{id}")]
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
                    RegisteredCount = t.Bookings.Sum(b => b.People),
                    AvailableSeats = t.MaxPeople - t.Bookings.Sum(b => b.People),
                    IsPast = t.Date < DateTime.Today,
                    Tags = t.Tags.Select(g => g.Name).ToList()
                })
                .FirstOrDefault();

            if (trip == null)
                return NotFound("Trip not found");

            return trip;
        }

        // POST api/trips?userId=000000018
        [HttpPost]
        public ActionResult<TripDto> Post([FromBody] string userId, [FromBody] CreateTripDto newTrip)
        {
            if (!IsAdmin(userId))
                return StatusCode(403, "Only admin can add trips");

            if (newTrip.Date < DateTime.Today)
                return BadRequest("Trip date cannot be in the past");

            var trip = new Trip
            {
                Name = newTrip.Name,
                Destination = newTrip.Destination,
                Date = newTrip.Date,
                Price = newTrip.Price,
                MaxPeople = newTrip.MaxPeople,
                Description = newTrip.Description,
                ImageUrl = newTrip.ImageUrl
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
                IsPast = false
            };
            return StatusCode(201, result);
        }

        // PUT api/trips/5?userId=000000018
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] string userId, [FromBody] CreateTripDto updatedTrip)
        {
            if (!IsAdmin(userId))
                return StatusCode(403, "Only admin can update trips");

            var trip = _db.Trips.FirstOrDefault(t => t.Id == id);
            if (trip == null)
                return NotFound("Trip not found");

            if (_db.Bookings.Any(b => b.TripId == id))
                return Conflict("Cannot update a trip that has bookings");

            trip.Name = updatedTrip.Name;
            trip.Destination = updatedTrip.Destination;
            trip.Date = updatedTrip.Date;
            trip.Price = updatedTrip.Price;
            trip.MaxPeople = updatedTrip.MaxPeople;
            trip.Description = updatedTrip.Description;
            trip.ImageUrl = updatedTrip.ImageUrl;

            _db.SaveChanges();
            return NoContent();
        }

        private bool IsAdmin(string userId)
        {
            return _db.Users.Any(u => u.Id == userId && u.Role == UserRole.Admin);
        }

        // DELETE api/<TripsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
