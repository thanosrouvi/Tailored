using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Tailored.Models;
using Tailored.Views.Data;

namespace Tailored.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PreferenceController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PreferenceController> _logger;

        public PreferenceController(AppDbContext context, ILogger<PreferenceController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult CreatePreference([FromForm] Preference preference, [FromForm] int UserID)
        {
            if (ModelState.IsValid)
            {
                
                var user = _context.User.FirstOrDefault(u => u.ID == UserID);

                if (user == null)
                {
                    return Unauthorized("The specified user does not exist.");
                }

                // Assign the user to the preference
                preference.User = user;

                _context.Preference.Add(preference);
                _context.SaveChanges();
                return RedirectToAction("Dashboard", "Home");
            }

            return BadRequest(ModelState);
        }

        [HttpPost("EditPreference")]
        public IActionResult EditPreference([FromForm] Preference updatedPreference)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if a preference with the given ID and UserID exists
            var existingPreference = _context.Preference
                .FirstOrDefault(p => p.UserID == updatedPreference.UserID && p.UserID == updatedPreference.UserID);

            if (existingPreference == null)
            {
                return NotFound("No preference found with the given ID for this user.");
            }

            // Update fields (you can customize which fields are editable)
            existingPreference.RoomSize = updatedPreference.RoomSize;
            existingPreference.ViewOfTheRoom = updatedPreference.ViewOfTheRoom;
            existingPreference.Parking = updatedPreference.Parking;
            existingPreference.Breakfast = updatedPreference.Breakfast;
            existingPreference.Accessibility = updatedPreference.Accessibility;
            existingPreference.Fireplace = updatedPreference.Fireplace;
            existingPreference.Jacuzzi = updatedPreference.Jacuzzi;
            existingPreference.Pool = updatedPreference.Pool;
            existingPreference.Diner = updatedPreference.Diner;
            existingPreference.Balcony = updatedPreference.Balcony;
            existingPreference.PartyAllowance = updatedPreference.PartyAllowance;

            _context.SaveChanges();

            return RedirectToAction("Dashboard", "Home");
        }



    }
}  
