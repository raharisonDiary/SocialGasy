using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace SocialGasy.Models
{
    [BsonIgnoreExtraElements]
    public class Citizen
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("CIN")]
        [Required(ErrorMessage = "Tsy maintsy fenoina ny laharana CIN")]
        public string CIN { get; set; } = string.Empty;

        [BsonElement("Nom")] 
        [Display(Name = "Anarana")]
        public string LastName { get; set; } = string.Empty;

        [BsonElement("Prenom")]
        [Display(Name = "Fanampin'anarana")]
        public string FirstName { get; set; } = string.Empty;

        [BsonElement("Neighborhood")] 
        [Display(Name = "Fokontany")]
        public string Neighborhood { get; set; } = string.Empty;

        [BsonElement("Address")]
        [Display(Name = "Adiresy")]
        public string Address { get; set; } = string.Empty;

        [BsonElement("PhoneNumber")]
        [Display(Name = "Laharana finday")]
        public string PhoneNumber { get; set; } = string.Empty; 

        [BsonElement("QrCodeData")]
        public string? QrCodeData { get; set; } 

        [BsonElement("RegisteredAt")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}