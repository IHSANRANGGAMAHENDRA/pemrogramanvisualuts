using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace VapeStore.Models
{
    public class Produk
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("nama_produk")]
        public string NamaProduk { get; set; } = null!;

        [BsonElement("kategori")]
        public string Kategori { get; set; } = null!;

        [BsonElement("harga")]
        public int Harga { get; set; }

        [BsonElement("stok")]
        public int Stok { get; set; }

        [BsonElement("deskripsi")]
        public string? Deskripsi { get; set; }

        [BsonElement("brand")]
        public string? Brand { get; set; }

        [BsonElement("gambar_url")]
        public string? GambarUrl { get; set; }
    }
}
