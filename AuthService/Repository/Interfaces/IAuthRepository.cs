using AuthService.Domain.Entities;
using System.Threading.Tasks;
namespace AuthService.Repositories
{
    public interface IAuthRepository
    {
        IQueryable<User> GetUserByEmail(string email);
        Task<bool> CreateUserAsync(User user);
    }
}
