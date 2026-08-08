using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using HotelGuestCheckin.Models.Entities;
using HotelGuestCheckin.Models.Repositories;

namespace HotelGuestCheckin.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Register
        public IActionResult Register() => View();

        // POST: /Account/Register
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                // Prevent duplicate usernames or emails
                if (UserRepository.Users.Any(u => u.Username == user.Username || u.EmailAddress == user.EmailAddress))
                {
                    ModelState.AddModelError("", "Username or Email already exists.");
                    return View(user);
                }

                UserRepository.Users.Add(user);
                return RedirectToAction("Login");
            }

            return View(user);
        }

        // GET: /Account/Login
        public IActionResult Login() => View();

        // POST: /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Username and Password are required.");
                return View();
            }

            var user = UserRepository.Users
                .FirstOrDefault(u => (u.Username == username || u.EmailAddress == username) && u.Password == password);

            if (user != null)
            {
                // Create claims for the logged-in user
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.EmailAddress),
                    new Claim("FullName", $"{user.FirstName} {user.LastName}")
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                // Issue authentication cookie
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "Guest");
            }

            ModelState.AddModelError("", "Invalid login attempt.");
            return View();
        }

        // GET: /Account/Logout
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
