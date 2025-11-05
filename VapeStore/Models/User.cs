using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace VapeStore.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("email")]
        public string Email { get; set; } = null!;

        [BsonElement("password_hash")]
        public string PasswordHash { get; set; } = null!;

        // Roles: "Admin" or "User"
        [BsonElement("role")]
        public string Role { get; set; } = "User";
    }
}


