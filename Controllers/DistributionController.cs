using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;
using SocialGasy.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace SocialGasy.Controllers
{
    [Authorize(Roles = "Agent,Admin")]
    public class DistributionController : Controller
    {
        private readonly IMongoCollection<Citizen> _citizens;
        private readonly IMongoCollection<Distribution> _distributions;
        private readonly IMongoCollection<Campaign> _campaigns;

        public DistributionController(IMongoDatabase database)
        {
            _citizens = database.GetCollection<Citizen>("Citizens");
            _distributions = database.GetCollection<Distribution>("Distributions");
            _campaigns = database.GetCollection<Campaign>("Campaigns");
        }

        [HttpGet]
        public async Task<IActionResult> Scan()
        {
            ViewBag.Campaigns = await _campaigns.Find(c => c.IsActive == true).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessScan(string cin, string campaignId, double lat, double lon)
        {
            try
            {
                var currentCampaign = await _campaigns.Find(c => c.Id == campaignId).FirstOrDefaultAsync();
                if (currentCampaign == null)
                    return Json(new { success = false, message = "Tsy hita ity hetsika ity!" });

                var citizen = await _citizens.Find(c => c.CIN == cin).FirstOrDefaultAsync();
                if (citizen == null) 
                    return Json(new { success = false, message = "Mponina tsy hita ao anaty lisitra!" });

                var efaNahazo = await _distributions.Find(d => 
                    d.CitizenId == citizen.Id && 
                    d.CampaignId == campaignId && 
                    d.IsValidated == true).AnyAsync();

                if (efaNahazo || (currentCampaign.BeneficiaryCINs != null && currentCampaign.BeneficiaryCINs.Contains(cin)))
                {
                    return Json(new { 
                        success = false, 
                        message = $"TSY MAHAZO: Efa nandray fanampiana tamin'ny hetsika '{currentCampaign.Name}' i {citizen.FirstName} {citizen.LastName}." 
                    });
                }

                if (currentCampaign.Items == null || !currentCampaign.Items.Any())
                    return Json(new { success = false, message = "Tsy misy entana voafaritra amin'ity hetsika ity." });

                foreach (var item in currentCampaign.Items)
                {
                    if (item.RemainingStock <= 0)
                    {
                        return Json(new { success = false, message = $"Efa lany ny tahiry ho an'ny {item.Name}!" });
                    }
                }

                // 5.(Collection Distribution)
                var dist = new Distribution
                {
                    CitizenId = citizen.Id,
                    CampaignId = campaignId, 
                    AgentId = User.Identity?.Name ?? "Agent",
                    Latitude = lat,
                    Longitude = lon,
                    IsValidated = true,
                    DistributedAt = DateTime.Now 
                };

                await _distributions.InsertOneAsync(dist);

                // 6. --- UPDATE CAMPAIGN
                foreach (var item in currentCampaign.Items)
                {
                    item.RemainingStock -= 1;
                }

                currentCampaign.BeneficiaryCINs ??= new List<string>();
                currentCampaign.DistributionLogs ??= new List<DistributionLog>();

                currentCampaign.BeneficiaryCINs.Add(cin);

                currentCampaign.DistributionLogs.Add(new DistributionLog {
                    CitizenCIN = cin,
                    ScannedAt = DateTime.Now,
                    ScannedByAgent = User.Identity?.Name
                });

                bool mbolaMisySisa = currentCampaign.Items.Any(i => i.RemainingStock > 0);
                if (!mbolaMisySisa)
                {
                    currentCampaign.IsActive = false;
                }

                await _campaigns.ReplaceOneAsync(c => c.Id == campaignId, currentCampaign);

                return Json(new { 
                    success = true, 
                    message = $"EKENA: Azon'i {citizen.FirstName} {citizen.LastName} raisina ny vatsy ({currentCampaign.Name})." 
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Olana: " + ex.Message });
            }
        }
    }
}