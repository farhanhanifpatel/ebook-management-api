using Book_System.Models.Domain;

namespace Book_System.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}