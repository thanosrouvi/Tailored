using Microsoft.AspNetCore.Mvc;
using Tailored.Models; // For the User model
using System;
using System.Linq; // Add this for LINQ methods like FirstOrDefault
using Tailored.Views.Data;

namespace Tailored.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("/Auth/SignUp")]
        public IActionResult SignUp([FromForm] User user)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Home/Signuppage.cshtml", user);
            }
            if (user.Password != user.VerifyPassword)
            {
                ModelState.AddModelError("VerifyPassword", "Password and Verify Password do not match.");
                return View("~/Views/Home/Signuppage.cshtml", user);
            }
            // Check if the user already exists
            var existingUser = _context.User.FirstOrDefault(u => u.Username == user.Username);
            if (existingUser != null)
            {
                ModelState.AddModelError("Username", "Username already exists.");
                return View("~/Views/Home/Signuppage.cshtml", user);
            }

            // Save the new user to the database
            _context.User.Add(user);
            _context.SaveChanges();

            // Retrieve the user ID and store it in the session
            var createdUser = _context.User.FirstOrDefault(u => u.Username == user.Username);
            if (createdUser != null)
            {
                HttpContext.Session.SetInt32("UserID", createdUser.ID);
            }

            // Redirect to the questionnaire page
            return RedirectToAction("questionnaire", "Home");
        }

       [HttpPost]
public IActionResult Login([FromForm] string username, [FromForm] string password)
{
    var user = _context.User.FirstOrDefault(u => u.Username == username && u.Password == password);
    if (user != null)
    {
        // Store the user ID in the session
        HttpContext.Session.SetInt32("UserID", user.ID);

        return RedirectToAction("Dashboard", "Home");
    }

    ViewBag.Error = "Invalid username or password";
    return View("~/Views/Home/Logpage.cshtml");
}

    }
}