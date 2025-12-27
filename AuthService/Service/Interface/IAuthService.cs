using System.Threading.Tasks;
using AuthService.DTOs;

namespace AuthService.Services
{
    public interface IAuthService
    {
        public  Task<LoginResponseDto?> LoginAsync(LoginDto dto);
        public  Task<bool> RegisterAsync(RegisterDto dto);
    }
}
