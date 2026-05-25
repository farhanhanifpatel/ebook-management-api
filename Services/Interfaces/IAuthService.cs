using Book_System.Models.DTOs;
using System.Threading.Tasks;

namespace Book_System.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
        Task<string> RegisterAdminAsync(AdminRegisterDto dto);
    }
}