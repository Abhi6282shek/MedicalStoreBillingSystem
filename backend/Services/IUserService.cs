using System.Threading.Tasks;
using backend.Models;

namespace backend.Services
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string username, string password);
    }
}
