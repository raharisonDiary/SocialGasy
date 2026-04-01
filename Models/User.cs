using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;
using System;

namespace SocialGasy.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("Username")]
        [Required(ErrorMessage = "Tsy maintsy fenoina ny anarana (Username)")]
        public string Username { get; set; } = string.Empty;

        [BsonElement("Password")]
        [Required(ErrorMessage = "Tsy maintsy fenoina ny teny miafina")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [BsonElement("FullName")]
        [Required(ErrorMessage = "Tsy maintsy fenoina ny anarana feno")]
        public string FullName { get; set; } = string.Empty;

        [BsonElement("Role")]
        public string Role { get; set; } = "Agent"; 

        [BsonElement("LoginToken")]
        public string? LoginToken { get; set; } 

        [BsonElement("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}