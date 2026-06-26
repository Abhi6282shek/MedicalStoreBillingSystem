using System.Threading.Tasks;
using backend.Models;
using backend.Repository;

namespace backend.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            return await _userRepository.ValidateUserAsync(username, password);
        }
    }
}
