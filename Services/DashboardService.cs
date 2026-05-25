using Book_System.Models.DTOs;
using Book_System.Repositories.Interfaces;
using Book_System.Services.Interfaces;
using System.Threading.Tasks;

namespace Book_System.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardStatsDto> GetStatsAsync()
        {
            return await _dashboardRepository.GetStatsAsync();
        }
    }
}