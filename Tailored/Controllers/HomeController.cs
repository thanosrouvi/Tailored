using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tailored.DTOs;
using Taliored.Models;
using System.Linq;
using Tailored.Views.Data;
using Microsoft.AspNetCore.Authentication;

namespace Taliored.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Questionnaire()
        {
            var userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            ViewData["UserID"] = userId;

            return View();
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Logpage()
        {
            return View();
        }

        public IActionResult Signuppage()
        {
            return View();
        }

        public IActionResult HotelCreation()
        {
            var userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            ViewData["UserID"] = userId;
            return View();
        }

        public IActionResult HotelEditor()
        {
            var userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            ViewData["UserID"] = userId;
            return View();
        }

        public IActionResult Dashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            ViewData["UserID"] = userId;
            return View();
        }

        public IActionResult Roomediting()
        {
            var userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            ViewData["UserID"] = userId;
            return View();
        }

        public IActionResult Roomcreation()
        {
            var userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            ViewData["UserID"] = userId;
            return View();
        }

        public IActionResult Roomdelete()
        {
            var userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            ViewData["UserID"] = userId;
            return View();
        }

        public IActionResult HotelDelete()
        {
            var userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            ViewData["UserID"] = userId;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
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
                    !_context.Booking.Any(b =>
                        b.RoomId == r.ID &&
                        b.StartDate.Date <= endDate &&
                        b.EndDate.Date >= startDate
                    )
                )
                .Select(r => new RoomDto
                {
                    ID = r.ID,
                    RoomName = r.RoomName,
                    RoomAbout = r.RoomAbout,
                    Price = r.Price,
                    NumberOfPeople = r.NumberOfPeople,
                    HotelName = r.Hotel.HotelName,
                    Location = r.Hotel.Location,
                    RoomImagePaths = r.RoomImages.Select(ri => ri.ImagePath).ToList()
                })
                .ToList();

            if (!availableRooms.Any())
            {
                return View("Results", new List<RoomDto>()); // Return an empty list to the Results view
            }

            return View("Results", availableRooms); // Pass the availableRooms to the Results view
        }
        public IActionResult Results()
        {
            var userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            ViewData["UserID"] = userId;
            return View();
        }
        public IActionResult MyBooking()
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            _logger.LogInformation($"UserID from session: {userId}");

            try
            {
                if (userId == null)
                {
                    return Unauthorized(new { Message = "User is not logged in." });
                }

                var userBookings = _context.Booking
                    .Include(b => b.Room)
                    .ThenInclude(r => r.Hotel)
                    .Where(b => b.UserId == userId)
                    .Select(b => new BookingViewModel
                    {
                        BookingId = b.ID,
                        RoomName = b.Room.RoomName,
                        HotelName = b.Room.Hotel.HotelName,
                        Location = b.Room.Hotel.Location,
                        StartDate = b.StartDate,
                        EndDate = b.EndDate,
                        BookingDate = b.BookingDate
                    })
                    .ToList();

                if (!userBookings.Any())
                {
                    return NotFound(new { Message = "No bookings found for the current user." });
                }

                return View("MyBooking", userBookings); // Pass the bookings to the view
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching user bookings.");
                return StatusCode(500, new { Message = "An error occurred while fetching bookings." });
            }
        }
        [HttpGet]
        public IActionResult PreferenceEditing()
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            var preference = _context.Preference.FirstOrDefault(p => p.UserID == userId);

            if (preference == null)
            {
                return NotFound("Preference not found for the specified user.");
            }

            ViewData["UserID"] = userId;
            return View("PreferenceEditing", preference);
        }
        
    }
}
