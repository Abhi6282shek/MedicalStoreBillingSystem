using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;

namespace backend.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly MedicalStoreDbContext _context;

        public UserRepository(MedicalStoreDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<User?> ValidateUserAsync(string username, string password)
        {
            // Plain text comparison as requested by default login system (admin / 1234)
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username && u.Password == password);
        }
    }
}
