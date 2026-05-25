using Book_System.Models.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Book_System.Repositories.Interfaces
{
    public interface IBookWriterRepository
    {
        Task AddAsync(BookWriter writer);
        Task<List<BookWriter>> GetAllAsync(int pageNumber, int pageSize, string? search, string? sortBy,
    bool isDescending);
        Task<BookWriter?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(BookWriter writer);
        Task<bool> DeleteAsync(int id);
    }
}