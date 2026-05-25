using Book_System.Models.Domain;
using System.Threading.Tasks;

namespace Book_System.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task CreateUserAsync(User user);
    }
}