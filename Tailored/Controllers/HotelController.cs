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


        public HotelController(AppDbContext context, IWebHostEnvironment env) // Inject IWebHostEnvironment
        {
            _context = context;
            _env = env; // Assign the injected IWebHostEnvironment to _env
        }


        [HttpPost("HotelCreation")]
        public IActionResult HotelCreation(Hotel hotel)
        {
            if (ModelState.IsValid)
            {
                var user = _context.User.FirstOrDefault(u => u.ID == hotel.UserId);

                if (user == null)
                {
                    ModelState.AddModelError("", "User not found");
                    return View("HotelCreation", hotel);
                }

                _context.Hotel.Add(hotel);
                _context.SaveChanges();

                // redirect to a confirmation page or wherever
                return RedirectToAction("Index", "Home");
            }

            return View("HotelCreation", hotel);
        }
        [HttpPost("EditHotel")]
        public IActionResult EditHotel([FromForm] Hotel updatedHotel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if a hotel with that name and user ID exists
            var existingHotel = _context.Hotel
                .FirstOrDefault(h => h.UserId == updatedHotel.UserId && h.HotelName == updatedHotel.HotelName);

            if (existingHotel == null)
            {
                return NotFound("No hotel found with the given name for this user.");
            }

            // Update fields (you can customize which fields are editable)
            existingHotel.Location = updatedHotel.Location;
            existingHotel.Description = updatedHotel.Description;

            _context.SaveChanges();

            return Ok(new { Message = "Hotel updated successfully", Hotel = existingHotel });
        }

        [HttpPost("Delete")]
        public IActionResult Delete([FromForm] string hotelName, [FromForm] int userId)
        {
            // Find the hotel by name and user ID
            var hotel = _context.Hotel.FirstOrDefault(h => h.HotelName == hotelName && h.UserId == userId);

            if (hotel == null)
            {
                return NotFound("Hotel not found or does not belong to the user.");
            }

            // Find all rooms associated with the hotel
            var rooms = _context.Room
                .Include(r => r.RoomImages) // Eagerly load room images
                .Where(r => r.HotelId == hotel.HotelId)
                .ToList();

            // Delete associated room images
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

            // Remove associated rooms
            _context.Room.RemoveRange(rooms);

            // Remove the hotel
            _context.Hotel.Remove(hotel);
            _context.SaveChanges();

            return Ok(new { Message = "Hotel deleted successfully." });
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
