using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;
using SocialGasy.Models;
using System.Security.Claims;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace SocialGasy.Controllers
{
    public class AuthController : Controller
    {
        private readonly IMongoCollection<User> _users;

        public AuthController(IMongoDatabase database)
        {
            _users = database.GetCollection<User>("Users");
        }

        // --- 1.  LOGIN (GET) ---
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            // redirection du page
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                    return RedirectToAction("Index", "Admin");
                
                return RedirectToAction("Index", "Campaign");
            }
            return View();
        }

        // --- 2. LOJIKA LOGIN ADMIN (POST - Username/Password) ---
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Fenoy ny Username sy Password.";
                return View();
            }

            var admin = await _users.Find(u => u.Username == username && u.Role == "Admin").FirstOrDefaultAsync();

            if (admin != null && admin.Password == password) 
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, admin.Username),
                    new Claim(ClaimTypes.Role, "Admin"),
                    new Claim("FullName", admin.FullName)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "Admin");
            }

            ViewBag.Error = "Username na Password diso (na tsy Admin ianao).";
            return View();
        }

        // --- 3. LOGIN AGENT (POST - Scan QR Code) ---
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> LoginByScan(string token)
        {
            if (string.IsNullOrEmpty(token))
                return Json(new { success = false, message = "QR Code tsy hita." });

            var agent = await _users.Find(u => u.LoginToken == token).FirstOrDefaultAsync();

            if (agent != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, agent.Username),
                    new Claim(ClaimTypes.Role, agent.Role),
                    new Claim("FullName", agent.FullName)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return Json(new { success = true, redirectUrl = Url.Action("Index", "Campaign") });
            }

            return Json(new { success = false, message = "QR Code tsy manan-kery." });
        }

        // --- 4. LOGOUT ---
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // --- 5. ACCESS DENIED ---
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            //  (Username ou Email)
            var userName = User.Identity?.Name;

            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.UserName = userName;
            
            return View();
        }
    }
}