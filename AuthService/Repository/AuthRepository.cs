using System.Linq;
using System.Threading.Tasks;
using AuthService.Data;
using AuthService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AuthDbContext _context;

        public AuthRepository(AuthDbContext context)
        {
            _context = context;
        }

        public IQueryable<User> GetUserByEmail(string email)
        {
            return _context.Users
                           .AsNoTracking()     
                           .Where(u => u.Email == email);
        }

        public async Task<bool> CreateUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
