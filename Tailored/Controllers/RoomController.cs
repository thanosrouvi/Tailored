using System.Data;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tailored.DTOs;
using Tailored.Models;
using Tailored.Views.Data;
using Taliored.Controllers;

namespace Tailored.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : Controller
    {
        private readonly ILogger<RoomController> _logger;                                                   
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        
        [HttpGet("{id}")]
        public IActionResult GetRoom(int id)
        {   
            var room = _context.Room.Include(r => r.RoomImages).FirstOrDefault(r => r.ID == id);
            if (room == null)
            {
                return NotFound();
            }

            var roomDto = new RoomDto
            {
                ID = room.ID,
                RoomName = room.RoomName,
                RoomImagePaths = room.RoomImages.Select(ri => ri.ImagePath).ToList()
            };

            return Ok(roomDto);
        }
        
        public RoomController(AppDbContext context, IWebHostEnvironment env, ILogger<RoomController> logger)
        {
            _context = context;
            _env = env;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        private bool IsCurrentUserHotelier()
        {
            return HttpContext.Session.GetString("IsHotelier") == "True";
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] Room room, [FromForm] List<IFormFile> roomImages, [FromForm] string HotelName, [FromForm] DateTime startDate, [FromForm] DateTime endDate)
        {
            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can create rooms.";
                return RedirectToAction("Dashboard", "Home");
            }

            if (!ModelState.IsValid)
            {
                TempData["FailMessage"] = "Please correct the errors and try again.";
                return RedirectToAction("Roomcreation", "Home");
            }

            if (roomImages == null || !roomImages.Any())
            {
                TempData["FailMessage"] = "Room Images are required.";
                return RedirectToAction("Roomcreation", "Home");
            }

            var userId = HttpContext.Session.GetInt32("UserID"); // Πάντα ο συνδεδεμένος χρήστης, ποτέ από τη φόρμα
            var hotel = await _context.Hotel.FirstOrDefaultAsync(h => h.HotelName == HotelName && h.UserId == userId);
            if (hotel == null) { 
                TempData["FailMessage"] = "Hotel not found or does not belong to user.";
                return RedirectToAction("Roomcreation", "Home");
            }
            room.HotelId = hotel.HotelId;

            if (roomImages != null && roomImages.Any())
            {
                room.RoomImages = new List<RoomImage>();

                foreach (var image in roomImages)
                {
                    var imagePath = Path.Combine("wwwroot/uploads", Guid.NewGuid() + Path.GetExtension(image.FileName));
                    var fullPath = Path.Combine(_env.ContentRootPath, imagePath);

                    Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    room.RoomImages.Add(new RoomImage
                    {
                        ImagePath = "/" + imagePath.Replace("wwwroot/", "")
                    });
                }
            }

            room.RoomAvailabilities = new List<RoomAvailability>
            {
                new RoomAvailability
                {
                    StartDate = startDate,
                    EndDate = endDate
                }
            };

            _context.Room.Add(room);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Room created successfully!";
            return RedirectToAction("Roomcreation", "Home");
        }

        [HttpPost("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromForm] Room room,
            [FromForm] List<IFormFile> roomImages,
            [FromForm] string HotelName,
            [FromForm] DateTime startDate,
            [FromForm] DateTime endDate)
        {
            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can edit rooms.";
                return RedirectToAction("Dashboard", "Home");
            }

            // Έλεγχος αν δόθηκε όνομα δωματίου (βασικός έλεγχος ότι η φόρμα συμπληρώθηκε)
            if (string.IsNullOrWhiteSpace(room.RoomName))
            {
                TempData["FailMessage"] = "Room name is required.";
                return RedirectToAction("Roomediting", "Home");
            }

            // Έλεγχος αν δόθηκε όνομα ξενοδοχείου
            if (string.IsNullOrWhiteSpace(HotelName))
            {
                TempData["FailMessage"] = "Hotel name is required.";
                return RedirectToAction("Roomediting", "Home");
            }

            // Έλεγχος ότι το ξενοδοχείο υπάρχει και ανήκει στον χρήστη
            var userId = HttpContext.Session.GetInt32("UserID"); // Πάντα ο συνδεδεμένος χρήστης, ποτέ από τη φόρμα
            var hotel = await _context.Hotel.FirstOrDefaultAsync(h => h.HotelName == HotelName && h.UserId == userId);
            if (hotel == null)
            {
                TempData["FailMessage"] = "Hotel not found or does not belong to user.";
                return RedirectToAction("Roomediting", "Home");
            }

            // Εύρεση του δωματίου με το όνομά του, μόνο μέσα στο ξενοδοχείο του χρήστη.
            // Έτσι δεν αλλάζει δωμάτιο άλλου ξενοδόχου που τυχαίνει να έχει το ίδιο όνομα.
            var existingRoom = await _context.Room
                .Include(r => r.RoomImages)
                .Include(r => r.RoomAvailabilities)
                .Include(r => r.Hotel)
                .FirstOrDefaultAsync(r => r.RoomName == room.RoomName && r.HotelId == hotel.HotelId);

            if (existingRoom == null)
            {
                TempData["FailMessage"] = "Room not found by name for this hotel.";
                return RedirectToAction("Roomediting", "Home");
            }

            // Επιβεβαίωση ότι το δωμάτιο ανήκει σε ξενοδοχείο του χρήστη
            if (existingRoom.Hotel?.UserId != userId)
            {
                TempData["FailMessage"] = "You don't have permission to edit this room.";
                return RedirectToAction("Roomediting", "Home");
            }

            // Ενημέρωση των στοιχείων του δωματίου
            existingRoom.RoomAbout = room.RoomAbout;
            existingRoom.RoomSize = room.RoomSize;
            existingRoom.ViewOfTheRoom = room.ViewOfTheRoom;
            existingRoom.Parking = room.Parking;
            existingRoom.Breakfast = room.Breakfast;
            existingRoom.Accessibility = room.Accessibility;
            existingRoom.Fireplace = room.Fireplace;
            existingRoom.Jacuzzi = room.Jacuzzi;
            existingRoom.Pool = room.Pool;
            existingRoom.Diner = room.Diner;
            existingRoom.Balcony = room.Balcony;
            existingRoom.PartyAllowance = room.PartyAllowance;
            existingRoom.NumberOfPeople = room.NumberOfPeople;
            existingRoom.Price = room.Price;
            existingRoom.HotelId = hotel.HotelId; // Ενημέρωση του ξενοδοχείου, αν άλλαξε

            // Ενημέρωση της διαθεσιμότητας. Αλλάζει η υπάρχουσα εγγραφή αντί να αντικατασταθεί
            // η συλλογή, ώστε το EF Core να παρακολουθεί σωστά τις αλλαγές.
            var existingAvailability = existingRoom.RoomAvailabilities.FirstOrDefault();
            if (existingAvailability != null)
            {
                existingAvailability.StartDate = startDate;
                existingAvailability.EndDate = endDate;
            }
            else
            {
                existingRoom.RoomAvailabilities.Add(new RoomAvailability
                {
                    StartDate = startDate,
                    EndDate = endDate
                });
            }

            // Διαχείριση φωτογραφιών (μόνο αν ανέβηκαν νέες)
            if (roomImages != null && roomImages.Any())
            {
                // Διαγραφή των παλιών φωτογραφιών
                foreach (var image in existingRoom.RoomImages.ToList())
                {
                    var fullPath = Path.Combine(_env.ContentRootPath, "wwwroot", image.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                        System.IO.File.Delete(fullPath);
                }
                existingRoom.RoomImages.Clear();

                // Προσθήκη των νέων φωτογραφιών
                foreach (var image in roomImages)
                {
                    var imagePath = Path.Combine("wwwroot/uploads", Guid.NewGuid() + Path.GetExtension(image.FileName));
                    var fullPath = Path.Combine(_env.ContentRootPath, imagePath);

                    Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    existingRoom.RoomImages.Add(new RoomImage
                    {
                        ImagePath = "/" + imagePath.Replace("wwwroot/", "")
                    });
                }
            }

            // Αποθήκευση των αλλαγών στη βάση
            _context.Room.Update(existingRoom);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Room Edited successfully!";
            return RedirectToAction("Roomediting", "Home");
        }

        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromForm] string roomName)
        {
            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can delete rooms.";
                return RedirectToAction("Dashboard", "Home");
            }

            var userId = HttpContext.Session.GetInt32("UserID"); // Πάντα ο συνδεδεμένος χρήστης, ποτέ από τη φόρμα
            var room = _context.Room
                .Include(r => r.RoomImages)
                .Include(r => r.Hotel)
                .FirstOrDefault(r => r.RoomName == roomName);

            if (room == null)
            {
                TempData["FailMessage"] = "Room not found.";
                return RedirectToAction("Roomdelete", "Home");
            }

            if (room.Hotel == null || room.Hotel.UserId != userId)
            {
                TempData["FailMessage"] = "Room does not belong to user.";
                return RedirectToAction("Roomdelete", "Home");
            }

            if (room.RoomImages != null)
            {
                foreach (var image in room.RoomImages)
                {
                    var fullPath = Path.Combine(_env.ContentRootPath, "wwwroot", image.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }
            }

            _context.Room.Remove(room);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Room deleted successfully!";
            return RedirectToAction("Roomdelete", "Home");
        }

        [HttpPost("BookRoom")]
        public IActionResult BookRoom([FromForm] int roomId, [FromForm] DateTime startDate, [FromForm] DateTime endDate)
        {
            // Ο χρήστης προκύπτει πάντα από το session, ποτέ από τη φόρμα
            var userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            _logger.LogInformation("Booking request: roomId={roomId}, startDate={startDate}, endDate={endDate}, userId={userId}", roomId, startDate, endDate, userId);

            // Επιστροφή στη σελίδα του δωματίου, για να δει ο χρήστης το μήνυμα
            IActionResult Fail(string message)
            {
                TempData["FailMessage"] = message;
                return RedirectToAction("RoomDetails", "Home", new
                {
                    id = roomId,
                    startDate = startDate.ToString("yyyy-MM-dd"),
                    endDate = endDate.ToString("yyyy-MM-dd")
                });
            }

            if (startDate == default || endDate == default || startDate > endDate)
            {
                return Fail("Invalid booking request. Please provide valid dates.");
            }

            startDate = startDate.Date;
            endDate = endDate.Date;

            try
            {
                // Λόγω της αυτόματης επανάληψης (Program.cs), οι συναλλαγές πρέπει να εκτελούνται μέσα σε execution strategy
                var error = _context.Database.CreateExecutionStrategy().Execute(() =>
                {
                    _context.ChangeTracker.Clear();
                    using var transaction = _context.Database.BeginTransaction(IsolationLevel.ReadCommitted);

                    // Κλείδωμα του δωματίου: οι ταυτόχρονες κρατήσεις του περιμένουν η μία την άλλη
                    var room = _context.Room
                        .FromSqlInterpolated($"SELECT * FROM `Room` WHERE `ID` = {roomId} FOR UPDATE")
                        .AsEnumerable()
                        .FirstOrDefault();
                    if (room == null)
                    {
                        return "Room not found.";
                    }

                    var isOffered = _context.RoomAvailabilities
                        .Any(ra => ra.RoomId == roomId && ra.StartDate.Date <= startDate && ra.EndDate.Date >= endDate);
                    if (!isOffered)
                    {
                        return "Room is not available for the selected dates.";
                    }

                    // Ίδιος κανόνας επικάλυψης με την αναζήτηση
                    var isBooked = _context.Booking
                        .Any(b => b.RoomId == roomId && b.StartDate.Date <= endDate && b.EndDate.Date >= startDate);
                    if (isBooked)
                    {
                        return "Room is already booked for the selected dates.";
                    }

                    var user = _context.User.FirstOrDefault(u => u.ID == userId);
                    if (user == null)
                    {
                        return "User not found.";
                    }

                    _context.Booking.Add(new Booking
                    {
                        RoomId = roomId,
                        UserId = user.ID,
                        StartDate = startDate,
                        EndDate = endDate,
                        BookingDate = DateTime.UtcNow
                    });
                    user.Level += 0.20;
                    _context.SaveChanges();
                    transaction.Commit();
                    return null;
                });

                if (error != null)
                {
                    _logger.LogWarning("Booking rejected for roomId={roomId}: {error}", roomId, error);
                    return Fail(error);
                }

                TempData["SuccessMessage"] = "Room booked successfully!";
                return RedirectToAction("Dashboard", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while booking the room.");
                return Fail("An error occurred while booking the room.");
            }
        }
    }
}
