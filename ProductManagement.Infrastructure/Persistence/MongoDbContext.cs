using MongoDB.Driver;
using ProductManagement.Core.Entities;
using ProductManagement.Core.Entities.Users;
using ProductManagement.Infrastructure.Configurations;

namespace ProductManagement.Infrastructure.Persistence
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(MongoSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            _database = client.GetDatabase(settings.DatabaseName);
        }

        public IMongoCollection<Product> Products =>
            _database.GetCollection<Product>("products");

        public IMongoCollection<Category> Categories =>
            _database.GetCollection<Category>("categories");

        public IMongoCollection<User> Users =>
            _database.GetCollection<User>("users");
    }
}
