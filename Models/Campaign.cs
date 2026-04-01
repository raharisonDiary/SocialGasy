using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SocialGasy.Models
{
    public class CampaignItem
    {
        [Required(ErrorMessage = "Tsy maintsy fenoina ny anaran'ny entana.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tsy maintsy fenoina ny isan'ny tahiry.")]
        [Range(1, int.MaxValue, ErrorMessage = "Tsy maintsy mihoatra ny 0 ny tahiry.")]
        public int InitialStock { get; set; }

        public int RemainingStock { get; set; }
    }

    [BsonIgnoreExtraElements] 
    public class Campaign
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [Required(ErrorMessage = "Tsy maintsy fenoina ny anaran'ny hetsika.")]
        [Display(Name = "Anaran'ny Hetsika")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Lisitry ny entana hozaraina")]
        public List<CampaignItem> Items { get; set; } = new List<CampaignItem>();

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Daty anombohana")]
        public DateTime StartDate { get; set; } = DateTime.Now;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Daty fiafarana")]
        public DateTime EndDate { get; set; } = DateTime.Now.AddMonths(1);

        [Display(Name = "Hetsika mbola mandeha")]
        public bool IsActive { get; set; } = true;

        [BsonElement("BeneficiaryCINs")]
        public List<string> BeneficiaryCINs { get; set; } = new List<string>();

        [BsonElement("DistributionLogs")]
        public List<DistributionLog> DistributionLogs { get; set; } = new List<DistributionLog>();
    }

    public class DistributionLog
    {
        public string CitizenCIN { get; set; } = string.Empty;
        public DateTime ScannedAt { get; set; } = DateTime.UtcNow;
        public string? ScannedByAgent { get; set; } 
    }
}