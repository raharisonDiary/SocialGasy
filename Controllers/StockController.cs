using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;
using SocialGasy.Models;

namespace SocialGasy.Controllers
{
    [Authorize]
    public class StockController : Controller
    {
        private readonly IMongoCollection<Stock> _stocks;

        public StockController(IMongoDatabase database)
        {
            _stocks = database.GetCollection<Stock>("Stocks");
        }

        // 1. Lisitry ny tahiry rehetra
        public async Task<IActionResult> Index()
        {
            var list = await _stocks.Find(_ => true).ToListAsync();
            return View(list);
        }

        [Authorize(Roles = "Admin")] 
        [HttpGet]
        public IActionResult Create() => View();

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Stock stock)
        {
            if (ModelState.IsValid)
            {
                await _stocks.InsertOneAsync(stock);
                return RedirectToAction(nameof(Index));
            }
            return View(stock);
        }
    }
}