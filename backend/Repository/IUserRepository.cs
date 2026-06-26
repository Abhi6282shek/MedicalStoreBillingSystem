using System.Threading.Tasks;
using backend.Models;

namespace backend.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> ValidateUserAsync(string username, string password);
    }
}
