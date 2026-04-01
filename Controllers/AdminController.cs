using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;
using SocialGasy.Models;
using SocialGasy.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SocialGasy.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class AdminController : Controller
    {
        private readonly IMongoCollection<User> _users; 
        private readonly QRCodeService _qrService;

        public AdminController(IMongoDatabase database, QRCodeService qrService)
        {
            _users = database.GetCollection<User>("Users");
            _qrService = qrService;
        }

        // 1. List (Users)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var list = await _users.Find(_ => true).ToListAsync();
            return View(list);
        }

        // 2. creation de compte d agent
        [HttpGet]
        public IActionResult CreateAgent()
        {
            return View();
        }

        // 3. creation user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAgent(User user) // Soloina User ny parameter
        {
            if (ModelState.IsValid)
            {
                var existing = await _users.Find(u => u.Username == user.Username).FirstOrDefaultAsync();
                if (existing != null)
                {
                    ModelState.AddModelError("Username", "Efa misy mampiasa io anarana io.");
                    return View(user);
                }

                //  Token et Role
                user.LoginToken = Guid.NewGuid().ToString();
                user.CreatedAt = DateTime.UtcNow;
                user.Role = "Agent";

                await _users.InsertOneAsync(user);

                TempData["Success"] = $"Voaforona soa aman-tsara ny compte an'i {user.FullName}";
                
                return RedirectToAction(nameof(ShowAgentQR), new { id = user.Id });
            }
            return View(user);
        }

        // 4. QR CODE
        [HttpGet]
        public async Task<IActionResult> ShowAgentQR(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _users.Find(u => u.Id == id).FirstOrDefaultAsync();
            if (user == null) return NotFound();

            return View(user);
        }

        // 5. photo QR CODE
        [HttpGet]
        public IActionResult GetAgentQRImage(string token)
        {
            if (string.IsNullOrEmpty(token)) return NotFound();

            var qrCodeBytes = _qrService.GenerateQRCode(token);
            return File(qrCodeBytes, "image/png");
        }

        // 6. delete USER (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAgent(string id)
        {
            var result = await _users.DeleteOneAsync(u => u.Id == id);
            if (result.DeletedCount > 0)
            {
                TempData["Success"] = "Voafafa ilay mpampiasa.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}