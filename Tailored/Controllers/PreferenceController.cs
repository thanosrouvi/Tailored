using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Tailored.Models;
using Tailored.Views.Data;

namespace Tailored.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PreferenceController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PreferenceController> _logger;

        public PreferenceController(AppDbContext context, ILogger<PreferenceController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost]
        public IActionResult CreatePreference([FromForm] Preference preference)
        {
            // Ο χρήστης προκύπτει πάντα από το session, ποτέ από τη φόρμα
            var userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            if (ModelState.IsValid)
            {
                
                var user = _context.User.FirstOrDefault(u => u.ID == userId);

                if (user == null)
                {
                    TempData["FailMessage"] = "The specified user does not exist.";
                    return RedirectToAction("questionnaire", "Home");
                }

                // Σύνδεση των προτιμήσεων με τον χρήστη
                preference.UserID = user.ID;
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
            // Ο χρήστης προκύπτει πάντα από το session, ποτέ από τη φόρμα
            var userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
            {
                return Unauthorized("User is not logged in.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Εύρεση των προτιμήσεων του συνδεδεμένου χρήστη
            var existingPreference = _context.Preference
                .FirstOrDefault(p => p.UserID == userId);

            if (existingPreference == null)
            {
                TempData["FailMessage"] = "No preference found with the given ID for this user.";
                return RedirectToAction("Dashboard", "Home");
            }

            // Ενημέρωση των πεδίων που επιτρέπεται να αλλάξουν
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
            TempData["SuccessMessage"] = "Preference edited successfully!";
            return RedirectToAction("Dashboard", "Home");
        }



    }
}  
