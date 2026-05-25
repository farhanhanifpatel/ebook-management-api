using Book_System.Models.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Book_System.Repositories.Interfaces
{
    public interface IBookRepository
    {
        Task AddAsync(Book book);

        Task<List<Book>> GetAllAsync(
            int pageNumber,
            int pageSize,
            int writerId,
            string? search,
            string? sortBy,
            bool isDescending);

        Task<Book?> GetByIdAsync(int id);

        Task<bool> UpdateAsync(Book book);

        Task<bool> DeleteAsync(int id);
    }
}