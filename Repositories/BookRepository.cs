using Book_System.Data;
using Book_System.Models.Domain;
using Book_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Book_System.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Book book)
        {
             _context.Books.Add(book);

            await _context.SaveChangesAsync();

        }

        public async Task<List<Book>> GetAllAsync(int pageNumber, int pageSize, int writerId, string? search, string? sortBy, bool isDescending)
        {
            var query = _context.Books.Include(x => x.BookWriter).AsQueryable();

            if(!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x => x.Title.Contains(search) || x.Genre.Contains(search) || x.Language.Contains(search));
            }

            if(!string.IsNullOrWhiteSpace(sortBy))
            {
                query = sortBy.ToLower() switch
                {
                    "title" => isDescending ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title),

                    "price" => isDescending
                        ? query.OrderByDescending(x => x.Price)
                        : query.OrderBy(x => x.Price),

                    "publisheddate" => isDescending
                       ? query.OrderByDescending(x => x.PublishedDate)
                       : query.OrderBy(x => x.PublishedDate),

                    _ => query
                };
            }

            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books.Include(x => x.BookWriter).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> UpdateAsync(Book book)
        {
            var existingBook =
                await _context.Books.FindAsync(book.Id);

            if (existingBook == null)
            {
                return false;
            }

            existingBook.Title = book.Title;
            existingBook.ISBN = book.ISBN;
            existingBook.Genre = book.Genre;
            existingBook.Pages = book.Pages;
            existingBook.Price = book.Price;
            existingBook.PublishedDate = book.PublishedDate;
            existingBook.Language = book.Language;
            existingBook.ImageUrl = book.ImageUrl;
            existingBook.IsAvailable = book.IsAvailable;
            existingBook.BookWriterId = book.BookWriterId;

            await _context.SaveChangesAsync();

            return true;
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var existingBook =
                await _context.Books.FindAsync(id);

            if (existingBook == null)
            {
                return false;
            }

            _context.Books.Remove(existingBook);

            await _context.SaveChangesAsync();

            return true;
        }

    }
}