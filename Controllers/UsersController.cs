using Microsoft.AspNetCore.Identity;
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
    public class UsersController : ControllerBase
    {
        private readonly DataContext _db;
        private readonly PasswordHasher<User> _hasher = new PasswordHasher<User>();

        public UsersController(DataContext db)
        {
            _db = db;
        }

        // GET: api/<UsersController>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IEnumerable<UserDto> Get()
        {
            return _db.Users.AsNoTracking()
                .Select(u => new UserDto { 
                    Id = u.Id, 
                    Name = u.Name, 
                    Role = u.Role.ToString() 
                })
                .ToList();
        }

        // GET api/users/012345678
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDto> Get(string id)
        {
            var user = _db.Users.AsNoTracking().FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound("User not found");

            return new UserDto { 
                Id = user.Id, 
                Name = user.Name, 
                Role = user.Role.ToString() };

        }

        // GET api/users/inactive
        [HttpGet("inactive")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<List<UserDto>> GetInactive()
        {
            return _db.Users.AsNoTracking()
                .Where(u => u.Role == UserRole.User && !u.Bookings.Any())
                .OrderBy(u => u.Name)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Role = u.Role.ToString()
                })
                .ToList();
        }

        // GET api/users/012345678/history
        [HttpGet("{id}/history")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<List<UserHistoryDto>> GetHistory(string id)
        {
            if (!_db.Users.Any(u => u.Id == id))
                return NotFound("User not found");

            var today = DateTime.Today;

            return _db.Bookings.AsNoTracking()
                .Where(b => b.UserId == id)
                .OrderByDescending(b => b.Trip.Date)
                .Select(b => new UserHistoryDto
                {
                    BookingId = b.Id,
                    CreatedAt = b.CreatedAt,
                    People = b.People,
                    TripId = b.TripId,
                    TripName = b.Trip.Name,
                    Destination = b.Trip.Destination,
                    TripDate = b.Trip.Date,
                    PricePerPerson = b.Trip.Price,
                    TotalPrice = b.People * b.Trip.Price,
                    IsPast = b.Trip.Date < today
                })
                .ToList();
        }

        // POST api/users   (register)
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public ActionResult<UserDto> Post([FromBody] RegisterDto newUser)
        {
            if (_db.Users.Any(u => u.Id == newUser.Id))
                return Conflict("A user with this ID already exists");

            if (_db.Users.Any(u => u.Name == newUser.Name))
                return Conflict("Username is already taken");

            var user = new User
            {
                Id = newUser.Id,
                Name = newUser.Name,
                Role = UserRole.User
            };
            user.PasswordHash = _hasher.HashPassword(user, newUser.Password);

            _db.Users.Add(user);
            _db.SaveChanges();

            var result = new UserDto { 
                Id = user.Id, 
                Name = user.Name, 
                Role = user.Role.ToString() 
            };
            return StatusCode(201, result);
        }

        // POST: api/users/login
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<UserDto> Login([FromBody] LoginDto login)
        {
            var user = _db.Users.FirstOrDefault(u => u.Name == login.Name);
            if (user == null)
                return Unauthorized("Invalid username or password");

            var check = _hasher.VerifyHashedPassword(user, user.PasswordHash, login.Password);
            if (check == PasswordVerificationResult.Failed)
                return Unauthorized("Invalid username or password");

            return new UserDto { 
                Id = user.Id, 
                Name = user.Name, 
                Role = user.Role.ToString() 
            };

        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
