using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Tailored.DTOs;
using Tailored.Models;
using Tailored.Views.Data;
using Taliored.Controllers;

namespace Tailored.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : ControllerBase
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
            _logger = logger ?? throw new ArgumentNullException(nameof(logger)); // Fix logger assignment

        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromForm] Room room, [FromForm] List<IFormFile> roomImages, [FromForm] int userId, [FromForm] string HotelName, [FromForm] DateTime startDate, [FromForm] DateTime endDate)
        {
            if (roomImages == null || !roomImages.Any())
            {
                return BadRequest(new { Message = "RoomImages are required." });
            }

            var hotel = _context.Hotel.FirstOrDefault(h => h.HotelName == HotelName && h.UserId == userId);
            if (hotel == null)
                return NotFound("Hotel not found or does not belong to user.");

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

            // Add room availability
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

            return Ok(new { Message = "Room created successfully", Room = room });
        }


        [HttpPost("Edit")]
        public async Task<IActionResult> Edit(
    [FromForm] int id, // Accept the ID as a separate parameter
    [FromForm] Room room,
    [FromForm] List<IFormFile> roomImages,
    [FromForm] int userId,
    [FromForm] string HotelName,
    [FromForm] DateTime startDate,
    [FromForm] DateTime endDate)
        {
            // Validate that the hotel exists and belongs to the user
            var hotel = _context.Hotel.FirstOrDefault(h => h.HotelName == HotelName && h.UserId == userId);
            if (hotel == null)
                return NotFound("Hotel not found or does not belong to the user.");

            // Find the existing room by ID
            var existingRoom = _context.Room
                .Include(r => r.RoomImages)
                .Include(r => r.RoomAvailabilities)
                .FirstOrDefault(r => r.RoomName == room.RoomName);


            if (existingRoom == null)
                return NotFound("Room not found.");

            // Update room details
            existingRoom.RoomName = room.RoomName;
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

            // Update room availability
            var existingAvailability = existingRoom.RoomAvailabilities.FirstOrDefault();
            if (existingAvailability != null)
            {
                existingAvailability.StartDate = startDate;
                existingAvailability.EndDate = endDate;
            }
            else
            {
                existingRoom.RoomAvailabilities = new List<RoomAvailability>
        {
            new RoomAvailability
            {
                StartDate = startDate,
                EndDate = endDate
            }
        };
            }

            // Handle uploaded images
            if (roomImages != null && roomImages.Any())
            {
                foreach (var image in existingRoom.RoomImages)
                {
                    var fullPath = Path.Combine(_env.ContentRootPath, "wwwroot", image.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                        System.IO.File.Delete(fullPath);
                }
                existingRoom.RoomImages.Clear();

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

            // Save changes to the database
            _context.Room.Update(existingRoom);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Room updated successfully", Room = existingRoom });
        }


        [HttpPost("Delete")]
        public IActionResult Delete([FromForm] string roomName, [FromForm] int userId)
        {
            // Find the room by name and include its images
            var room = _context.Room
                .Include(r => r.RoomImages) // Eagerly load RoomImages
                .Include(r => r.Hotel)      // Eagerly load Hotel for validation
                .FirstOrDefault(r => r.RoomName == roomName);

            if (room == null)
            {
                return NotFound("Room not found.");
            }

            // Validate that the user owns the hotel associated with the room
            if (room.Hotel == null || room.Hotel.UserId != userId)
            {
                return Unauthorized("You do not have permission to delete this room.");
            }

            // Delete associated room images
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

            // Remove the room from the database
            _context.Room.Remove(room);
            _context.SaveChanges();

            return Ok(new { Message = "Room deleted successfully." });
        }

        [HttpPost("BookRoom")]
        public IActionResult PurchaseRoom([FromForm] int roomId, [FromForm] DateTime startDate, [FromForm] DateTime endDate, [FromForm] int userId)
        {
            // Log all received values
            _logger.LogInformation("Received parameters: roomId={roomId}, startDate={startDate}, endDate={endDate}, userId={userId}");

            if (startDate == default || endDate == default || startDate > endDate)
            {
                _logger.LogWarning("Invalid dates received: startDate={startDate}, endDate={endDate}");
                return BadRequest(new { Message = "Invalid booking request. Please provide valid dates." });
            }

            try
            {
                // Validate the room ID and date range
                var roomAvailability = _context.RoomAvailabilities
                    .FirstOrDefault(ra => ra.RoomId == roomId && ra.StartDate <= startDate && ra.EndDate >= endDate);

                if (roomAvailability == null)
                {
                    _logger.LogWarning("Room not available: roomId={roomId}, startDate={startDate}, endDate={endDate}");
                    return NotFound(new { Message = "Room is not available for the selected dates." });
                }

                // Check if the user exists
                var user = _context.User.FirstOrDefault(u => u.ID == userId);
                if (user == null)
                {
                    _logger.LogWarning("User not found: userId={userId}", userId);
                    return NotFound(new { Message = "User not found." });
                }

                // Create a new booking record
                var booking = new Booking
                {
                    RoomId = roomId,
                    UserId = userId,
                    StartDate = startDate,
                    EndDate = endDate,
                    BookingDate = DateTime.UtcNow
                };

                // Add the booking to the database
                _context.Booking.Add(booking);
                _context.SaveChanges();

                _logger.LogInformation("Room booking successful for roomId={roomId}, userId={userId}");
                return Ok(new { Message = "Room booked successfully.", BookingId = booking.ID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while booking the room.");
                return StatusCode(500, new { Message = "An error occurred while booking the room." });
            }
        }




    }

}
