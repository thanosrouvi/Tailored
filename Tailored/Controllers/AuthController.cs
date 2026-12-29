using Microsoft.AspNetCore.Mvc;
using Tailored.Models; // Για το μοντέλο User
using System;
using System.Linq; // Για μεθόδους LINQ όπως η FirstOrDefault
using Tailored.Views.Data;
using Microsoft.AspNetCore.Identity;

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
            // Έλεγχος αν ο χρήστης υπάρχει ήδη
            var existingUser = _context.User.FirstOrDefault(u => u.Username == user.Username);
            if (existingUser != null)
            {
                ModelState.AddModelError("Username", "Username already exists.");
                return View("~/Views/Home/Signuppage.cshtml", user);
            }
            var passwordHasher = new PasswordHasher<User>();
            user.Password = passwordHasher.HashPassword(user, user.Password);

            _context.User.Add(user);
            _context.SaveChanges();

            // Το ID του χρήστη αποθηκεύεται στο session
            var createdUser = _context.User.FirstOrDefault(u => u.Username == user.Username);
            if (createdUser != null)
            {
                HttpContext.Session.SetInt32("UserID", createdUser.ID);
                HttpContext.Session.SetString("IsHotelier", createdUser.IsHotelier.ToString());
            }

            // Μετάβαση στο ερωτηματολόγιο
            return RedirectToAction("questionnaire", "Home");
        }

       [HttpPost]
public IActionResult Login([FromForm] string username, [FromForm] string password)
{
        var user = _context.User.FirstOrDefault(u => u.Username == username);

    if (user != null)
    {
        var passwordHasher = new PasswordHasher<User>();
        var result = passwordHasher.VerifyHashedPassword(user, user.Password, password);

        if (result == PasswordVerificationResult.Success)
        {
            HttpContext.Session.SetInt32("UserID", user.ID);
            HttpContext.Session.SetString("IsHotelier", user.IsHotelier.ToString());
            return RedirectToAction("Dashboard", "Home");
        }
    }

    ViewBag.Error = "Invalid username or password";
    return View("~/Views/Home/Logpage.cshtml");
}

    }
}