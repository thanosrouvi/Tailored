using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tailored.Views.Data;
using Tailored.DTOs;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Tailored.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResultsController : Controller
    {
        private readonly ILogger<RoomController> _logger;
        private readonly AppDbContext _context;

        public ResultsController(AppDbContext context, ILogger<RoomController> logger)
        {
            _context = context;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger)); // Διόρθωση στην ανάθεση του logger

        }

        /*[HttpGet("AvailableRooms")]
        public IActionResult GetAvailableRooms([FromQuery] string location, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int numPeople, [FromQuery] int userId)
        {
            if (string.IsNullOrEmpty(location) || startDate == default || endDate == default || numPeople <= 0 || userId <= 0)
            {
                return BadRequest("Invalid search parameters.");
            }

            // Ανάκτηση των προτιμήσεων του χρήστη
            var userPreferences = _context.Preference.FirstOrDefault(p => p.UserID == userId);
            if (userPreferences == null)
            {
                return NotFound("User preferences not found.");
            }

            Console.WriteLine($"User Preferences: {userPreferences}");

            // Από τις startDate και endDate κρατιέται μόνο η ημερομηνία
            startDate = startDate.Date;
            endDate = endDate.Date;

            // Ερώτημα που αποκλείει δωμάτια με επικαλυπτόμενες κρατήσεις
            var availableRooms = _context.Room
                .Include(r => r.RoomAvailabilities)
                .Include(r => r.Hotel)
                .Where(r =>
                    r.Hotel.Location.ToLower().Contains(location.ToLower()) &&
                    r.NumberOfPeople >= numPeople &&
                    r.RoomAvailabilities.Any(ra =>
                        ra.StartDate.Date <= startDate && ra.EndDate.Date >= endDate
                    ) &&
                    !_context.Booking
                        .Where(b => b.StartDate.Date <= endDate && b.EndDate.Date >= startDate)
                        .Select(b => b.RoomId)
                        .Contains(r.ID)
                )
                .Select(r => new
                {
                    Room = r,
                    PreferenceScore = (
                        (r.RoomSize == userPreferences.RoomSize ? 1 : 0) +
                        (r.ViewOfTheRoom == userPreferences.ViewOfTheRoom ? 1 : 0) +
                        (r.Parking == userPreferences.Parking ? 1 : 0) +
                        (r.Breakfast == userPreferences.Breakfast ? 1 : 0) +
                        (r.Accessibility == userPreferences.Accessibility ? 1 : 0) +
                        (r.Fireplace == userPreferences.Fireplace ? 1 : 0) +
                        (r.Jacuzzi == userPreferences.Jacuzzi ? 1 : 0) +
                        (r.Pool == userPreferences.Pool ? 1 : 0) +
                        (r.Diner == userPreferences.Diner ? 1 : 0) +
                        (r.Balcony == userPreferences.Balcony ? 1 : 0) +
                        (r.PartyAllowance == userPreferences.PartyAllowance ? 1 : 0)
                    )
                })
                .OrderByDescending(r => r.PreferenceScore)
                .ThenBy(r => r.Room.Price)
                .ToList()
                .Select(r => new RoomDto
                {
                    ID = r.Room.ID,
                    RoomName = r.Room.RoomName,
                    RoomAbout = r.Room.RoomAbout,
                    Price = r.Room.Price,
                    NumberOfPeople = r.Room.NumberOfPeople,
                    HotelName = r.Room.Hotel.HotelName,
                    Location = r.Room.Hotel.Location
                })
                .ToList();

            if (!availableRooms.Any())
            {
                return NotFound("No available rooms found for the given criteria.");
            }

            return Ok(availableRooms);
        }*/
    }
}
