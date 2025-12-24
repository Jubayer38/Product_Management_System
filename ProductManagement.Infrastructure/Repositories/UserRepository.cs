using MongoDB.Driver;
using ProductManagement.Core.Entities.Users;
using ProductManagement.Core.Interface;
using ProductManagement.Infrastructure.Persistence;
using System.Threading.Tasks;

namespace ProductManagement.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IMongoCollection<User> _users;

        public UserRepository(MongoDbContext context)
        {
            _users = context.Users;
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _users.Find(u => u.Username == username).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(User user)
        {
            await _users.InsertOneAsync(user);
        }

        public async Task<bool> ExistsAsync(string username)
        {
            var count = await _users.CountDocumentsAsync(u => u.Username == username);
            return count > 0;
        }
    }
}

