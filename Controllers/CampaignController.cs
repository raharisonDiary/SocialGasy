using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;
using SocialGasy.Models;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace SocialGasy.Controllers
{
    [Authorize]
    public class CampaignController : Controller
    {
        private readonly IMongoCollection<Campaign> _campaigns;

        public CampaignController(IMongoDatabase database)
        {
            _campaigns = database.GetCollection<Campaign>("Campaigns");
        }

        // 1. Liste des campagn
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var list = await _campaigns.Find(_ => true)
                                       .SortByDescending(c => c.StartDate)
                                       .ToListAsync();
            return View(list);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create() 
        {
            var campaign = new Campaign();
            campaign.Items.Add(new CampaignItem()); 
            return View(campaign);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Campaign campaign)
        {
            if (ModelState.IsValid)
            {
                if (campaign.Items != null && campaign.Items.Any())
                {
                    foreach (var item in campaign.Items)
                    {
                        item.RemainingStock = item.InitialStock;
                    }
                }

                campaign.BeneficiaryCINs = new List<string>();
                campaign.DistributionLogs = new List<DistributionLog>();
                
                await _campaigns.InsertOneAsync(campaign);
                TempData["Success"] = $"Voaforona ny hetsika {campaign.Name}";
                return RedirectToAction(nameof(Index));
            }

            return View(campaign);
        }

        // 4. DETAILS
        public async Task<IActionResult> Details(string id)
        {
            var campaign = await _campaigns.Find(c => c.Id == id).FirstOrDefaultAsync();
            if (campaign == null) return NotFound();
            return View(campaign);
        }

        // 5. EDIT (GET)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(string id)
        {
            var campaign = await _campaigns.Find(c => c.Id == id).FirstOrDefaultAsync();
            if (campaign == null) return NotFound();

            return View(campaign);
        }

        // 6. EDIT (POST)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Campaign campaign)
        {
            if (id != campaign.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var existing = await _campaigns.Find(c => c.Id == id).FirstOrDefaultAsync();
                if (existing == null) return NotFound();

                int efaNahazo = existing.BeneficiaryCINs?.Count ?? 0;

                if (campaign.Items != null)
                {
                    foreach (var item in campaign.Items)
                    {
                        //  (existing item)
                        var existingItem = existing.Items?.FirstOrDefault(i => i.Name == item.Name);
                        
                        if (existingItem != null)
                        {
                        
                            item.RemainingStock = item.InitialStock - (existingItem.InitialStock - existingItem.RemainingStock);
                            
                        
                            if (item.RemainingStock < 0) item.RemainingStock = 0;
                        }
                        else
                        {
                            item.RemainingStock = item.InitialStock;
                        }
                    }
                }

                campaign.BeneficiaryCINs = existing.BeneficiaryCINs;
                campaign.DistributionLogs = existing.DistributionLogs;
                
                await _campaigns.ReplaceOneAsync(c => c.Id == id, campaign);
                TempData["Success"] = "Voahitsy ny hetsika sy ny tahiry.";
                return RedirectToAction(nameof(Index));
            }
            return View(campaign);
        }

        // 7. DELETE
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _campaigns.DeleteOneAsync(c => c.Id == id);
            TempData["Success"] = "Voafafa ny hetsika.";
            return RedirectToAction(nameof(Index));
        }
    }
}