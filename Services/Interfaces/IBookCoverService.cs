using Book_System.Models.Domain;
using Book_System.Models.DTOs;
using System.Threading.Tasks;

namespace Book_System.Services.Interfaces
{
    public interface IBookCoverService
    {
        Task<BookCover> CreateAsync(
            CreateBookCoverDto dto);

        Task<BookCover?> GetByBookIdAsync(
            int bookId);

        Task<BookCover?> GetByIdAsync(
            int id);

        Task<BookCover?> UpdateAsync(
            int id,
            UpdateBookCoverDto dto);

        Task<bool> DeleteAsync(int id);
    }
}