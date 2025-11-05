using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace VapeStore.Models
{
    public class Customer
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("nama")]
        public string Nama { get; set; } = null!;

        [BsonElement("email")]
        public string Email { get; set; } = null!;

        [BsonElement("no_telp")]
        public string NoTelp { get; set; } = null!;

        [BsonElement("alamat")]
        public string Alamat { get; set; } = null!;
    }
}
