using Book_System.Data;
using Book_System.Models.DTOs;
using Book_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;


namespace Book_System.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetStatsAsync()
        {
            return new DashboardStatsDto
            {
                TotalBooks = await _context.Books.CountAsync(),
                TotalWriters = await _context.BookWriters.CountAsync(),
                TotalUsers = await _context.Users.CountAsync()
            };
        }
    }
}