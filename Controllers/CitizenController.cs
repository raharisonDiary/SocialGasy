using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;
using SocialGasy.Models;
using SocialGasy.Services;

namespace SocialGasy.Controllers
{
    [Authorize] 
    public class CitizenController : Controller
    {
        private readonly IMongoCollection<Citizen> _citizens;
        private readonly QRCodeService _qrService;

        public CitizenController(IMongoDatabase database, QRCodeService qrService)
        {
            _citizens = database.GetCollection<Citizen>("Citizens");
            _qrService = qrService;
        }

        // 1. List popul
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var list = await _citizens.Find(_ => true).ToListAsync();
            return View(list);
        }

        // 2. (CREATE - GET)
        [HttpGet]
        public IActionResult Create() => View();

        // 3.  (CREATE - POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Citizen citizen)
        {
            if (ModelState.IsValid)
            {
                // CIN (Anti-Doublon)
                var existing = await _citizens.Find(c => c.CIN == citizen.CIN).FirstOrDefaultAsync();
                if (existing != null)
                {
                    TempData["Error"] = "Efa misy mampiasa io CIN io.";
                    return View(citizen);
                }

                citizen.QrCodeData = citizen.CIN; 
                citizen.RegisteredAt = DateTime.UtcNow;

                await _citizens.InsertOneAsync(citizen);
                TempData["Success"] = "Voasoratra soa aman-tsara i " + citizen.LastName;
                return RedirectToAction(nameof(Index));
            }
            return View(citizen);
        }

        // 4. (DETAILS)
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var citizen = await _citizens.Find(c => c.Id == id).FirstOrDefaultAsync();
            if (citizen == null) return NotFound();
            
            return View(citizen);
        }

        // 5. (EDIT - GET)
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var citizen = await _citizens.Find(c => c.Id == id).FirstOrDefaultAsync();
            if (citizen == null) return NotFound();

            return View(citizen);
        }

        // 6.(EDIT - POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Citizen citizen)
        {
            if (id != citizen.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    citizen.QrCodeData = citizen.CIN;

                    await _citizens.ReplaceOneAsync(c => c.Id == id, citizen);
                    
                    TempData["Success"] = "Voahova soa aman-tsara ny mombamomba an'i " + citizen.LastName;
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Nisy olana teo am-panovana: " + ex.Message;
                }
            }
            return View(citizen);
        }

        // 7.  (DELETE - GET)
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var citizen = await _citizens.Find(c => c.Id == id).FirstOrDefaultAsync();
            if (citizen == null) return NotFound();

            return View(citizen);
        }

        // 8.(DELETE - POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var result = await _citizens.DeleteOneAsync(c => c.Id == id);
            
            if (result.DeletedCount > 0)
            {
                TempData["Success"] = "Voafafa soa aman-tsara ilay mponina.";
            }
            else
            {
                TempData["Error"] = "Tsy hita ilay mponina hofafana.";
            }
            
            return RedirectToAction(nameof(Index));
        }

        // 9. (ENDPOINT)
        [HttpGet]
        public async Task<IActionResult> ShowQRCode(string id)
        {
            var citizen = await _citizens.Find(c => c.Id == id).FirstOrDefaultAsync();
            if (citizen == null || string.IsNullOrEmpty(citizen.QrCodeData))
            {
                return NotFound();
            }

            // QRCodeService
            var qrCodeBytes = _qrService.GenerateQRCode(citizen.QrCodeData);
            return File(qrCodeBytes, "image/png");
        }
    }
}