using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using SocialGasy.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace SocialGasy.Controllers
{
    public class AccountController : Controller
    {
        private readonly IMongoCollection<User> _users;

        public AccountController(IMongoDatabase database)
        {
            // "Users"
            _users = database.GetCollection<User>("Users");
        }

        // --- LOGIN ---
        [HttpGet]
        public IActionResult Login()
        {
            return View("~/Views/Auth/Login.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _users.Find(u => u.Username == username && u.Password == password).FirstOrDefaultAsync();

            if (user != null)
            {
                var claims = new List<Claim> {
                    new Claim(ClaimTypes.Name, user.Username ?? "User"),
                    new Claim(ClaimTypes.Role, user.Role ?? "Agent")
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Username na Password diso!";
            return View("~/Views/Auth/Login.cshtml");
        }

        // --- REGISTER ---
        [HttpGet]
        public IActionResult Register()
        {
            return View("~/Views/Auth/Register.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(User newUser)
        {

            var exists = await _users.Find(u => u.Username == newUser.Username).AnyAsync();
            if (exists)
            {
                ViewBag.Error = "Efa misy mampiasa io anarana io!";
                return View("~/Views/Auth/Register.cshtml");
            }

            if (string.IsNullOrEmpty(newUser.Role))
            {
                newUser.Role = "Agent";
            }

            await _users.InsertOneAsync(newUser);
            
            return RedirectToAction("Login");
        }

        // --- ACCESS DENIED ---
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View("~/Views/Auth/AccessDenied.cshtml");
        }

        // --- LOGOUT ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}