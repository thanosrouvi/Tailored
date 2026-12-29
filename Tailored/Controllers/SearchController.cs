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
        public IActionResult GetAvailableRooms([FromQuery] string location, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int numPeople)
        {
            // Ο χρήστης προκύπτει πάντα από το session, ποτέ από το αίτημα
            var userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            if (string.IsNullOrEmpty(location) || startDate == default || endDate == default || numPeople <= 0)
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

            // Ερώτημα που αποκλείει δωμάτια με επικαλυπτόμενες κρατήσεις
            var availableRooms = _context.Room
                .Include(r => r.RoomAvailabilities)
                .Include(r => r.Hotel)
                .Include(r => r.RoomImages)
                .Where(r =>
                    r.Hotel.Location.ToLower().Contains(location.ToLower()) &&
                    r.NumberOfPeople >= numPeople &&
                    r.RoomAvailabilities.Any(ra =>
                        ra.StartDate.Date <= startDate && ra.EndDate.Date >= endDate
                    ) &&
                    !_context.Booking
                        .Where(b => b.StartDate.Date <= endDate && b.EndDate.Date >= startDate) // Σύγκριση μόνο της ημερομηνίας
                        .Select(b => b.RoomId)
                        .Contains(r.ID) // Αποκλεισμός δωματίων με επικαλυπτόμενες κρατήσεις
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
                .OrderByDescending(r => r.PreferenceScore) // Ταξινόμηση κατά βαθμολογία ταύτισης
                .ThenBy(r => r.Room.Price) // Σε ισοβαθμία, ταξινόμηση κατά τιμή
                .ToList()
                .Select(r => new RoomDto
                {
                    ID = r.Room.ID,
                    RoomName = r.Room.RoomName,
                    RoomAbout = r.Room.RoomAbout,
                    Price = r.Room.Price,
                    NumberOfPeople = r.Room.NumberOfPeople,
                    HotelName = r.Room.Hotel.HotelName,
                    Location = r.Room.Hotel.Location,
                    RoomImagePaths = r.Room.RoomImages.Select(img => img.ImagePath).ToList()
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

            return Ok( availableRooms);
        }



        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await HttpContext.SignOutAsync("CookieAuth"); // Αποσύνδεση του χρήστη
                HttpContext.Session.Clear(); // Διαγραφή των δεδομένων του session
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
                // Ανάκτηση του ID του χρήστη από το session
                var userId = HttpContext.Session.GetInt32("UserID");

                if (userId == null)
                {
                    return Unauthorized(new { Message = "User is not logged in." });
                }

                // Εύρεση του χρήστη με βάση το ID
                var user = _context.User.FirstOrDefault(u => u.ID == userId);
                if (user == null)
                {
                    return NotFound(new { Message = "User not found." });
                }

                // Εύρεση και διαγραφή των προτιμήσεών του
                var preferences = _context.Preference.Where(p => p.UserID == userId).ToList();
                if (preferences.Any())
                {
                    _context.Preference.RemoveRange(preferences);
                }

                // Διαγραφή του χρήστη
                _context.User.Remove(user);

                // Αποθήκευση των αλλαγών στη βάση
                _context.SaveChanges();

                // Καθαρισμός του session μετά τη διαγραφή του χρήστη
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
