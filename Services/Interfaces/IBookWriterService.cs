using Book_System.Models.Domain;
using Book_System.Models.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Book_System.Services.Interfaces
{
    public interface IBookWriterService
    {
        Task<BookWriter> CreateAsync(CreateWriterDto dto);
        Task<List<BookWriter>> GetAllAsync(int pageNumber, int pageSize, string? search, string? sortBy,
    bool isDescending);
        Task<BookWriter?> GetByIdAsync(int id);
        //Task<bool> UpdateAsync(int id, UpdateWriterDto dto);
        Task<BookWriter?> UpdateAsync(int id, UpdateWriterDto dto);
        Task<bool> DeleteAsync(int id);
    }
}