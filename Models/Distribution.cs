using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace SocialGasy.Models
{
    public class Distribution
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // ---  (RELATIONS) ---
        
        [BsonRepresentation(BsonType.ObjectId)]
        public string? CitizenId { get; set; }

        [BsonRepresentation(BsonType.ObjectId)]
        public string? CampaignId { get; set; }

        public string? StockId { get; set; } 

        public string AgentId { get; set; } = string.Empty;

        public double QuantityDelivered { get; set; } = 1;
        public DateTime DistributedAt { get; set; } = DateTime.UtcNow;

        // --- SECURITY & STATUS ---
        public string? OtpCode { get; set; } 
        public bool IsValidated { get; set; } = true; 

        // --- GEOLOCALISATION ---
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}