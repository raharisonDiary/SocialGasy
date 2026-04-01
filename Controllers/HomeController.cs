using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;
using SocialGasy.Models;

namespace SocialGasy.Controllers;

[Authorize] 
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IMongoCollection<Citizen> _citizens;
    private readonly IMongoCollection<Campaign> _campaigns;
    private readonly IMongoCollection<Distribution> _distributions;

    public HomeController(ILogger<HomeController> logger, IMongoDatabase database)
    {
        _logger = logger;
        
        _citizens = database.GetCollection<Citizen>("Citizens");
        _campaigns = database.GetCollection<Campaign>("Campaigns");
        _distributions = database.GetCollection<Distribution>("Distributions");
    }

    public async Task<IActionResult> Index()
    {
        try 
        {
            var totalCitizens = await _citizens.CountDocumentsAsync(_ => true);
            var totalCampaigns = await _campaigns.CountDocumentsAsync(_ => true);
            var totalDistributions = await _distributions.CountDocumentsAsync(_ => true);

            double coverageRate = 0;
            if (totalCitizens > 0)
            {
                coverageRate = (double)totalDistributions / totalCitizens * 100;
            }

            ViewBag.TotalCitizens = totalCitizens;
            ViewBag.TotalCampaigns = totalCampaigns;
            ViewBag.TotalDistributions = totalDistributions;
            ViewBag.CoverageRate = Math.Round(coverageRate, 1);

            var recentCampaigns = await _campaigns.Find(_ => true)
                                                 .Sort(Builders<Campaign>.Sort.Descending(c => c.Id))
                                                 .Limit(5)
                                                 .ToListAsync();

            return View(recentCampaigns);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur Dashboard");
            
            ViewBag.TotalCitizens = 0;
            ViewBag.TotalCampaigns = 0;
            ViewBag.TotalDistributions = 0;
            ViewBag.CoverageRate = 0;
            
            return View(new List<Campaign>());
        }
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}