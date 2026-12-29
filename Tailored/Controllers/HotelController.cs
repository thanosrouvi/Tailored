using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tailored.Models;
using Tailored.Views.Data;
using System.IO;
using Tailored.DTOs;

namespace Tailored.Controllers
{
    [Route("Hotel")]
    public class HotelController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;


        public HotelController(AppDbContext context, IWebHostEnvironment env) // Εισαγωγή του IWebHostEnvironment (dependency injection)
        {
            _context = context;
            _env = env; // Αποθήκευση του IWebHostEnvironment στο _env
        }

        private bool IsCurrentUserHotelier()
        {
            return HttpContext.Session.GetString("IsHotelier") == "True";
        }

        [HttpPost("HotelCreation")]
        [ValidateAntiForgeryToken]
        public IActionResult HotelCreation(Hotel hotel)
        {
            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can create hotels.";
                return RedirectToAction("Dashboard", "Home");
            }

            if (ModelState.IsValid)
            {
                var userId = HttpContext.Session.GetInt32("UserID"); // Πάντα ο συνδεδεμένος χρήστης, ποτέ από τη φόρμα
                var user = _context.User.FirstOrDefault(u => u.ID == userId);

                if (user == null)
                {
                    TempData["FailMessage"] = "The user does not exist.";
                    return RedirectToAction("HotelCreation", "Home"); 
                }

                hotel.UserId = user.ID;
                _context.Hotel.Add(hotel);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Hotel created successfully!";
                return RedirectToAction("HotelCreation", "Home");
            }

            // Διόρθωση: δεν υπάρχει φάκελος Views/Hotel, οπότε το View("HotelCreation", hotel)
            // δεν θα έβρισκε τη σελίδα. Γι' αυτό γίνεται ανακατεύθυνση στη σωστή διεύθυνση.
            TempData["FailMessage"] = "Please correct the errors and try again.";
            return RedirectToAction("HotelCreation", "Home");
        }
        [HttpPost("EditHotel")]
        [ValidateAntiForgeryToken]
        public IActionResult EditHotel([FromForm] Hotel updatedHotel)
        {
            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can edit hotels.";
                return RedirectToAction("Dashboard", "Home");
            }

            if (!ModelState.IsValid)
            {
                // Διόρθωση: το BadRequest(ModelState) επέστρεφε σφάλμα JSON και όχι μήνυμα για τον
                // χρήστη, σε αντίθεση με τις υπόλοιπες μεθόδους του controller.
                TempData["FailMessage"] = "Please correct the errors and try again.";
                return RedirectToAction("HotelEditor", "Home");
            }

            // Έλεγχος αν ο συνδεδεμένος χρήστης έχει ξενοδοχείο με αυτό το όνομα
            var userId = HttpContext.Session.GetInt32("UserID"); // Πάντα ο συνδεδεμένος χρήστης, ποτέ από τη φόρμα
            var existingHotel = _context.Hotel
                .FirstOrDefault(h => h.UserId == userId && h.HotelName == updatedHotel.HotelName);

            if (existingHotel == null)
            {
                TempData["FailMessage"] = "No hotel found with the given name for this user.";
                return RedirectToAction("HotelEditor", "Home");
            }

            // Ενημέρωση των πεδίων που επιτρέπεται να αλλάξουν
            existingHotel.Location = updatedHotel.Location;
            existingHotel.Description = updatedHotel.Description;

            _context.SaveChanges();

            TempData["SuccessMessage"] = "Hotel updated successfully";
            return RedirectToAction("HotelEditor", "Home");
        }

        [HttpPost("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete([FromForm] string hotelName)
        {
            if (!IsCurrentUserHotelier())
            {
                TempData["FailMessage"] = "Only hoteliers can delete hotels.";
                return RedirectToAction("Dashboard", "Home");
            }

            // Εύρεση του ξενοδοχείου με βάση το όνομα και τον συνδεδεμένο χρήστη
            var userId = HttpContext.Session.GetInt32("UserID"); // Πάντα ο συνδεδεμένος χρήστης, ποτέ από τη φόρμα
            var hotel = _context.Hotel.FirstOrDefault(h => h.HotelName == hotelName && h.UserId == userId);

            if (hotel == null)
            {
                TempData["FailMessage"] = "No hotel found with the given name for this user.";
                return RedirectToAction("HotelDelete", "Home");
            }

            // Εύρεση όλων των δωματίων του ξενοδοχείου
            var rooms = _context.Room
                .Include(r => r.RoomImages) // Φόρτωση και των φωτογραφιών των δωματίων
                .Where(r => r.HotelId == hotel.HotelId)
                .ToList();

            // Διαγραφή των φωτογραφιών των δωματίων
            foreach (var room in rooms)
            {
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
            }

            // Διαγραφή των δωματίων
            _context.Room.RemoveRange(rooms);

            // Διαγραφή του ξενοδοχείου
            _context.Hotel.Remove(hotel);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Hotel deleted successfully";
            return RedirectToAction("HotelDelete", "Home");
        }
        [HttpGet("Home/RoomDetails/{id}")]
        public IActionResult RoomDetails(int id)
        {
            var room = _context.Room
                .Include(r => r.Hotel)
                .Include(r => r.RoomImages)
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
    }

}
