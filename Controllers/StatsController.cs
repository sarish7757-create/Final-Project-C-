using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.DTOs;
using TripPlanner.Linq;
using TripPlanner.Models.Enums;

namespace TripPlanner.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatsController : ControllerBase
    {
        private const int MaxTopTrips = 50;
        private readonly DataContext _db;

        public StatsController(DataContext db)
        {
            _db = db;
        }

        // GET api/stats/destinations
        [HttpGet("destinations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<DestinationStatsDto>> GetDestinations()
        {
            var query = _db.Bookings.AsNoTracking()
                .Where(b => b.Status == BookingStatus.Active)
                .GroupBy(b => b.Trip.Destination)
                .Select(g => new DestinationStatsDto
                {
                    Destination = g.Key,
                    BookingsCount = g.Count(),
                    TotalPeople = g.Sum(b => b.People)
                })
                .OrderByDescending(d => d.TotalPeople)
                .ThenBy(d => d.Destination);

            Console.WriteLine(query.ToQueryString());

            return query.ToList();
        }

        // GET api/stats/top-trips?n=5
        [HttpGet("top-trips")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<List<TopTripDto>> GetTopTrips([FromQuery] int n = 5)
        {
            if (n < 1 || n > MaxTopTrips)
                return BadRequest($"n must be between 1 and {MaxTopTrips}");

            return _db.Trips.AsNoTracking()
                .OrderByDescending(t => t.Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.People))
                .ThenBy(t => t.Id)
                .Take(n)
                .Select(t => new TopTripDto
                {
                    TripId = t.Id,
                    TripName = t.Name,
                    Destination = t.Destination,
                    Date = t.Date,
                    RegisteredCount = t.Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.People)
                })
                .ToList();
        }

        // GET api/stats/revenue הכנסה/רווחים
        [HttpGet("revenue")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<TripRevenueDto>> GetRevenue()
        {
            var query = _db.Trips.AsNoTracking()
                .Select(t => new TripRevenueDto
                {
                    TripId = t.Id,
                    TripName = t.Name,
                    Destination = t.Destination,
                    Price = t.Price,
                    TotalPeople = t.Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.People),
                    Revenue = t.Bookings.Where(b => b.Status == BookingStatus.Active).Sum(b => b.People * t.Price)
                })
                .OrderByDescending(r => r.Revenue)
                .ThenBy(r => r.TripId);

            Console.WriteLine(query.ToQueryString());

            return query.ToList();
        }
    }
}