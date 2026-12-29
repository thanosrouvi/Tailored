using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tailored.Views.Data;
using System.Linq;
using Microsoft.Extensions.Logging;
using Tailored.DTOs;

namespace Tailored.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<BookingController> _logger;

        public BookingController(AppDbContext context, ILogger<BookingController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("UserBookings")]
        public IActionResult GetUserBookings()
        {
            var userId = HttpContext.Session?.GetInt32("UserID");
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

                // Επιστρέφει πάντα 200 OK με τη λίστα, ακόμα και αν είναι άδεια.
                // Η σελίδα αποφασίζει τι θα δείξει όταν δεν υπάρχουν κρατήσεις, δεν γίνεται ανακατεύθυνση από το API.
                return Ok(userBookings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching user bookings.");
                return StatusCode(500, new { Message = "An error occurred while fetching bookings." });
            }
        }
    }
}
