using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tailored.DTOs;
using Taliored.Models;
using Newtonsoft.Json;
using System.Linq;
using Tailored.Views.Data;
using Microsoft.AspNetCore.Authentication;

namespace Taliored.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _clientFactory;


        public HomeController(AppDbContext context, ILogger<HomeController> logger, IHttpClientFactory clientFactory)
        {
            _context = context;
            _logger = logger;
            _clientFactory = clientFactory;
        }

        private bool IsCurrentUserHotelier()
        {
            return HttpContext.Session.GetString("IsHotelier") == "True";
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

            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can create hotels.";
                return RedirectToAction("Dashboard");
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

            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can edit hotels.";
                return RedirectToAction("Dashboard");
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

            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can edit rooms.";
                return RedirectToAction("Dashboard");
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

            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can create rooms.";
                return RedirectToAction("Dashboard");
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

            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can delete rooms.";
                return RedirectToAction("Dashboard");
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

            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can delete hotels.";
                return RedirectToAction("Dashboard");
            }

            ViewData["UserID"] = userId;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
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
                TempData["FailMessage"] = "Invalid search parameters.";
                return RedirectToAction("Dashboard");
            }

            var userPreferences = _context.Preference.FirstOrDefault(p => p.UserID == userId);
            if (userPreferences == null)
            {
                TempData["FailMessage"] = "User preferences not found.";
                return RedirectToAction("Dashboard");
            }

            startDate = startDate.Date;
            endDate = endDate.Date;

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
                    Location = r.Room.Hotel.Location,
                    RoomImagePaths = r.Room.RoomImages.Select(img => img.ImagePath).ToList()
                })
                .ToList();

            if (!availableRooms.Any())
            {
                TempData["FailMessage"] = "No available rooms found.";
                return RedirectToAction("Dashboard");
            }

            return View("Results", availableRooms);
        }
        [HttpGet("Home/Results")]
        public IActionResult Results([FromQuery] string location, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] int numPeople)
        {
            // Ο χρήστης προκύπτει πάντα από το session, ποτέ από το αίτημα
            var userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            if (string.IsNullOrEmpty(location) || startDate == default || endDate == default || numPeople <= 0)
            {
                TempData["FailMessage"] = "Invalid search parameters.";
                return RedirectToAction("Dashboard");
            }

            var userPreferences = _context.Preference.FirstOrDefault(p => p.UserID == userId);
            if (userPreferences == null)
            {
                TempData["FailMessage"] = "User preferences not found.";
                return RedirectToAction("Dashboard");
            }

            startDate = startDate.Date;
            endDate = endDate.Date;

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
                    Location = r.Room.Hotel.Location,
                    RoomImagePaths = r.Room.RoomImages.Select(img => img.ImagePath).ToList()
                })
                .ToList();

            if (!availableRooms.Any())
            {
                TempData["FailMessage"] = "No available rooms found.";
                return RedirectToAction("Dashboard");
            }

            return View("Results", availableRooms);
        }

        public IActionResult RoomDetails(int id, DateTime startDate, DateTime endDate)
        {
            var room = _context.Room
                .Include(r => r.Hotel)
                .Include(r => r.RoomImages)
                .Include(r => r.RoomAvailabilities)
                .FirstOrDefault(r => r.ID == id);

            if (room == null)
            {
                return NotFound("Room not found.");
            }

            var roomDto = new RoomDto
            {
                ID = room.ID,
                RoomName = room.RoomName,
                RoomAbout = room.RoomAbout,
                Price = room.Price,
                NumberOfPeople = room.NumberOfPeople,
                HotelName = room.Hotel.HotelName,
                Location = room.Hotel.Location,
                RoomImagePaths = room.RoomImages?.Select(img => img.ImagePath).ToList()
            };

            return View("RoomDetails", roomDto);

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

                // Εμφανίζεται πάντα η σελίδα MyBooking, είτε υπάρχουν κρατήσεις είτε όχι.
                // Η ίδια η σελίδα καλύπτει την περίπτωση που δεν υπάρχουν κρατήσεις.
                return View("MyBooking", userBookings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching user bookings.");
                TempData["FailMessage"] = "An error occurred while fetching bookings.";
                return RedirectToAction("Dashboard", "Home");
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
