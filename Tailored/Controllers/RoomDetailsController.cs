using Microsoft.AspNetCore.Mvc;
using Tailored.DTOs;
using Tailored.Views.Data;

namespace Tailored.Controllers
{
    [Route("Room")]
    public class RoomDetailsController : Controller
    {
        private readonly AppDbContext _context;

        public RoomDetailsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("Details/{id}")]
        public IActionResult GetRoomDetails(int id)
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

            return View("~/Views/Home/RoomDetails.cshtml", roomDto);

        }
    }
}
