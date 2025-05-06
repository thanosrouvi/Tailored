using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tailored.Models;
using Tailored.DTOs;
using System.Linq;
using Tailored.Views.Data;
using  Tailored.DTOs;
using Microsoft.AspNetCore.Authentication;
using Taliored.Controllers;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Runtime.CompilerServices;
namespace Tailored.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<SearchController> _logger;


        public SearchController(AppDbContext context, ILogger<SearchController> logger)
        {
            _context = context;
            _logger = logger;

        }

        [HttpGet("AvailableRooms")]
        public IActionResult GetAvailableRooms([FromQuery] string location, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int numPeople, [FromQuery] int userId)
        {
            if (string.IsNullOrEmpty(location) || startDate == default || endDate == default || numPeople <= 0 || userId <= 0)
            {
                return BadRequest("Invalid search parameters.");
            }

            // Retrieve user preferences
            var userPreferences = _context.Preference.FirstOrDefault(p => p.ID == userId);
            if (userPreferences == null)
            {
                return NotFound("User preferences not found.");
            }

            Console.WriteLine($"User Preferences: {userPreferences}");

            // Normalize startDate and endDate to only include the date part
            startDate = startDate.Date;
            endDate = endDate.Date;
            var overlappingBookings = _context.Booking
                .Where(b => b.StartDate.Date <= endDate && b.EndDate.Date >= startDate)
                .ToList();

            foreach (var booking in overlappingBookings)
            {
                Console.WriteLine($"Overlapping Booking: RoomId={booking.RoomId}, StartDate={booking.StartDate}, EndDate={booking.EndDate}");
            }

            var sqlQuery = _context.Room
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
                .ToQueryString();
            startDate = startDate.ToUniversalTime().Date;
            endDate = endDate.ToUniversalTime().Date;

            Console.WriteLine($"Generated SQL Query: {sqlQuery}");

            // Query to exclude rooms with overlapping bookings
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
                        .Where(b => b.StartDate.Date <= endDate && b.EndDate.Date >= startDate) // Compare only the date parts
                        .Select(b => b.RoomId)
                        .Contains(r.ID) // Exclude rooms with overlapping bookings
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
                .OrderByDescending(r => r.PreferenceScore) // Sort by preference score
                .ThenBy(r => r.Room.Price) // Secondary sort by price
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

            var availableRooms2 = _context.Room
                .Include(r => r.RoomAvailabilities)
                .Include(r => r.Hotel)
                .Where(r =>
                    r.Hotel.Location.ToLower().Contains(location.ToLower()) &&
                    r.NumberOfPeople >= numPeople &&
                    r.RoomAvailabilities.Any(ra =>
                        ra.StartDate.Date <= startDate && ra.EndDate.Date >= endDate
                    ) &&
                    !_context.Booking.Any(b =>
                        b.RoomId == r.ID &&
                        b.StartDate.Date <= endDate &&
                        b.EndDate.Date >= startDate
                    )
                )
                .ToList();
            foreach (var room in availableRooms2)
            {
                Console.WriteLine($"Available Room: {room.RoomName}, RoomId={room.ID}");
            }
            foreach (var room in availableRooms)
            {
                Console.WriteLine($"Available Room: {room.RoomName}, RoomId={room.ID}");
            }

            if (!availableRooms.Any())
            {
                return NotFound("No available rooms found for the given criteria.");
            }

            return Ok(availableRooms); // Changed from View to Ok for returning JSON response
        }



        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await HttpContext.SignOutAsync("CookieAuth"); // Sign out the user
                HttpContext.Session.Clear(); // Clear session data
                return Ok(new { Message = "User logged out successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout.");
                return StatusCode(500, new { Message = "An error occurred while logging out." });
            }
        }
        [HttpDelete("DeleteCurrentUser")]
        public IActionResult DeleteCurrentUser()
        {
            try
            {
                // Retrieve the current user's ID from the session
                var userId = HttpContext.Session.GetInt32("UserID");

                if (userId == null)
                {
                    return Unauthorized(new { Message = "User is not logged in." });
                }

                // Find the user by ID
                var user = _context.User.FirstOrDefault(u => u.ID == userId);
                if (user == null)
                {
                    return NotFound(new { Message = "User not found." });
                }

                // Find and delete associated preferences
                var preferences = _context.Preference.Where(p => p.UserID == userId).ToList();
                if (preferences.Any())
                {
                    _context.Preference.RemoveRange(preferences);
                }

                // Delete the user
                _context.User.Remove(user);

                // Save changes to the database
                _context.SaveChanges();

                // Clear the session after deleting the user
                HttpContext.Session.Clear();

                return Ok(new { Message = "User and associated preferences deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting the current user.");
                return StatusCode(500, new { Message = "An error occurred while deleting the user." });
            }
        }

    }
}
