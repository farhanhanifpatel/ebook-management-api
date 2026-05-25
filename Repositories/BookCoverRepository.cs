using Book_System.Data;
using Book_System.Models.Domain;
using Book_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Book_System.Repositories
{
    public class BookCoverRepository : IBookCoverRepository
    {
        private readonly AppDbContext _context;

        public BookCoverRepository(
            AppDbContext context)
        {
            _context = context;
        }

        // CREATE
        public async Task<BookCover> AddAsync(
            BookCover cover)
        {
            _context.BookCovers.Add(cover);

            await _context.SaveChangesAsync();

            return cover;
        }

        // GET BY BOOK ID
        public async Task<BookCover?> GetByBookIdAsync(
            int bookId)
        {
            return await _context.BookCovers
                .Include(x => x.Book)
                .FirstOrDefaultAsync(
                    x => x.BookId == bookId);
        }

        // GET BY ID
        public async Task<BookCover?> GetByIdAsync(
            int id)
        {
            return await _context.BookCovers
                .Include(x => x.Book)
                .FirstOrDefaultAsync(
                    x => x.Id == id);
        }

        // UPDATE
        public async Task<BookCover?> UpdateAsync(
            BookCover cover)
        {
            var existingCover =
                await _context.BookCovers
                    .FirstOrDefaultAsync(
                        x => x.Id == cover.Id);

            if (existingCover == null)
            {
                return null;
            }

            existingCover.ImageUrl =
                cover.ImageUrl;

            existingCover.ThumbnailUrl =
                cover.ThumbnailUrl;

            existingCover.ColorTheme =
                cover.ColorTheme;

            existingCover.DesignType =
                cover.DesignType;

            await _context.SaveChangesAsync();

            return existingCover;
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var cover =
                await _context.BookCovers
                    .FirstOrDefaultAsync(
                        x => x.Id == id);

            if (cover == null)
            {
                return false;
            }

            _context.BookCovers.Remove(cover);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}