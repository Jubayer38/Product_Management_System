using ProductManagement.Core.Entities.Users;
using System.Threading.Tasks;

namespace ProductManagement.Core.Interface
{
    public interface IUserRepository
    {
        Task<User> GetByUsernameAsync(string username);
        Task CreateAsync(User user);
        Task<bool> ExistsAsync(string username);
    }
}

