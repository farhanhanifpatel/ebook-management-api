using Book_System.Models.DTOs;
using System.Threading.Tasks;

namespace Book_System.Repositories.Interfaces
{
    public interface IDashboardRepository
    {
        Task<DashboardStatsDto> GetStatsAsync();
    }
}