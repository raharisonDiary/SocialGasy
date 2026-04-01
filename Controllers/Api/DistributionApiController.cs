using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using SocialGasy.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace SocialGasy.Controllers.Api
{
    [Route("api/distribution")]
    [ApiController]
    public class DistributionApiController : ControllerBase
    {
        private readonly IMongoCollection<Citizen> _citizens;
        private readonly IMongoCollection<Distribution> _distributions;
        private readonly IMongoCollection<Campaign> _campaigns;

        public DistributionApiController(IMongoDatabase database)
        {
            _citizens = database.GetCollection<Citizen>("Citizens");
            _distributions = database.GetCollection<Distribution>("Distributions");
            _campaigns = database.GetCollection<Campaign>("Campaigns");
        }

        // 1. SCAN 
        [HttpPost("scan")]
        public async Task<IActionResult> Scan([FromBody] ScanRequest request)
        {
            if (string.IsNullOrEmpty(request.RawData))
                return BadRequest(new { message = "Data scanner tsy misy." });

            try 
            {
                string raw = request.RawData.Trim();
                string cin = raw;

                if (raw.Contains("CITIZEN-ID:"))
                {
                    var parts = raw.Split(new[] { "CITIZEN-ID:" }, StringSplitOptions.None);
                    if (parts.Length > 1)
                        cin = parts[1].Split('-')[0].Trim();
                }

                // popul
                var citizen = await _citizens.Find(c => c.CIN == cin || c.Id == cin).FirstOrDefaultAsync();
                if (citizen == null) 
                    return NotFound(new { message = $"Tsy hita ny mponina: {cin}" });

                // Campaign
                var campaign = await _campaigns.Find(c => c.Id == request.CampaignId).FirstOrDefaultAsync();
                if (campaign == null) 
                    return NotFound(new { message = "Hetsika tsy hita ao amin'ny database." });

                // result scan
                var alreadyDistributed = await _distributions.Find(d => 
                    d.CitizenId == citizen.Id && 
                    d.CampaignId == campaign.Id && 
                    d.IsValidated == true).AnyAsync();

                if (alreadyDistributed)
                    return BadRequest(new { message = $"TSY MAHAZO: Efa nandray fanampiana tamin'ny hetsika '{campaign.Name}' i {citizen.FirstName}." });

                // stock
                if (campaign.Items == null || !campaign.Items.Any())
                    return BadRequest(new { message = "Tsy misy entana voafaritra amin'ity hetsika ity." });

                foreach (var item in campaign.Items)
                {
                    if (item.RemainingStock <= 0)
                    {
                        return BadRequest(new { message = $"Efa lany ny tahiry ho an'ny {item.Name}!" });
                    }
                }

                // resultat stock
                var dist = new Distribution { 
                    CitizenId = citizen.Id, 
                    CampaignId = campaign.Id, 
                    DistributedAt = DateTime.UtcNow,
                    AgentId = "Mobile-API",
                    IsValidated = true,
                    QuantityDelivered = 1
                };

                await _distributions.InsertOneAsync(dist);

                // UPDATE STOCK
                foreach (var item in campaign.Items)
                {
                    item.RemainingStock -= 1;
                }

                //nouvel Campaign
                await _campaigns.ReplaceOneAsync(c => c.Id == campaign.Id, campaign);

                // depot stock
                bool mbolaMisySisa = campaign.Items.Any(i => i.RemainingStock > 0);
                if (!mbolaMisySisa)
                {
                    await _campaigns.UpdateOneAsync(c => c.Id == campaign.Id, 
                        Builders<Campaign>.Update.Set(c => c.IsActive, false));
                }

                return Ok(new { 
                    success = true,
                    message = $"EKENA: Azon'i {citizen.FirstName} {citizen.LastName} raisina ny vatsy ({campaign.Name}).",
                    citizenName = $"{citizen.FirstName} {citizen.LastName}"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Nisy olana: " + ex.Message });
            }
        }
    }

    public class ScanRequest 
    { 
        public string RawData { get; set; } = ""; 
        public string CampaignId { get; set; } = ""; 
    }
}