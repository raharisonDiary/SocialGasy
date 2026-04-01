using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;
using SocialGasy.Models;

namespace SocialGasy.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class StatsController : Controller
    {
        private readonly IMongoCollection<Citizen> _citizens;
        private readonly IMongoCollection<Stock> _stocks;
        private readonly IMongoCollection<Distribution> _distributions;

        public StatsController(IMongoDatabase database)
        {
            _citizens = database.GetCollection<Citizen>("Citizens");
            _stocks = database.GetCollection<Stock>("Stocks");
            _distributions = database.GetCollection<Distribution>("Distributions");
        }

        public async Task<IActionResult> Index()
        {
            // 1. nmbr popul
            ViewBag.TotalCitizens = await _citizens.CountDocumentsAsync(_ => true);

            // 2.(Validated)
            ViewBag.TotalDistributed = await _distributions.CountDocumentsAsync(d => d.IsValidated == true);

            // 3. (Somme de Quantity)
            var stocks = await _stocks.Find(_ => true).ToListAsync();
            ViewBag.RemainingStock = stocks.Sum(s => s.Quantity);

            // 4.(Recent Activity)
            var recentDistributions = await _distributions.Find(d => d.IsValidated == true)
                                        .SortByDescending(d => d.DistributedAt)
                                        .Limit(5)
                                        .ToListAsync();

            return View(recentDistributions);
        }
    }
}