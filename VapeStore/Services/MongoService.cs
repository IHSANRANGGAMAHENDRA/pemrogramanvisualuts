using MongoDB.Driver;
using VapeStore.Models;
using Microsoft.Extensions.Options;

namespace VapeStore.Services
{
    public class MongoSettings
    {
        public string ConnectionString { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
    }

    public class MongoService
    {
        private readonly IMongoDatabase _database;

        public MongoService(IOptions<MongoSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            _database = client.GetDatabase(settings.Value.DatabaseName);
        }

        // Koleksi Customer
        public IMongoCollection<Customer> Customers =>
            _database.GetCollection<Customer>("customers");

        // Koleksi Produk
        public IMongoCollection<Produk> Produks =>
            _database.GetCollection<Produk>("produks");

        // Koleksi Users
        public IMongoCollection<User> Users =>
            _database.GetCollection<User>("users");
    }
}
