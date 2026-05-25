using Book_System.Models.Domain;
using System.Threading.Tasks;

namespace Book_System.Repositories.Interfaces
{
    public interface IBookCoverRepository
    {
        Task<BookCover> AddAsync(BookCover cover);

        Task<BookCover?> GetByBookIdAsync(int bookId);

        Task<BookCover?> GetByIdAsync(int id);

        Task<BookCover?> UpdateAsync(BookCover cover);

        Task<bool> DeleteAsync(int id);
    }
}