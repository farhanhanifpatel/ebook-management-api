using Book_System.Models.Domain;
using Book_System.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Book_System.Services.Interfaces
{
    public interface IBookService
    {
        Task<Book> CreateAsync(CreateBookDto dto);

        Task<List<Book>> GetAllAsync(
            int pageNumber,
            int pageSize,
            int writerId,
            string? search,
            string? sortBy,
            bool isDescending);

        Task<Book?> GetByIdAsync(int id);

        Task<Book?> UpdateAsync(
            int id,
            UpdateBookDto dto);

        Task<bool> DeleteAsync(int id);
    }
}