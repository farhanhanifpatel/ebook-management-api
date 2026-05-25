using Book_System.Data;
using Book_System.Models.Domain;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Book_System.Repositories.Interfaces;

namespace Book_System.Repositories
{
    public class BookWriterRepository : IBookWriterRepository
    {
        private readonly AppDbContext _context;

        public BookWriterRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(BookWriter writer)
        {
            _context.BookWriters.Add(writer);
            await _context.SaveChangesAsync();
        }

        public async Task<List<BookWriter>> GetAllAsync(int pageNumber, int pageSize, string? search, string? sortBy,
    bool isDescending)
        {
            var query = _context.BookWriters.AsQueryable();

            if(!string.IsNullOrEmpty(search))
            {
                query = query.Where(x =>
                   x.FullName.Contains(search) ||
                   x.Email.Contains(search) ||
                   x.Country.Contains(search));
            }

            // Sorting
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                query = sortBy.ToLower() switch
                {
                    "fullname" => isDescending
                        ? query.OrderByDescending(x => x.FullName)
                        : query.OrderBy(x => x.FullName),

                    "createdat" => isDescending
                        ? query.OrderByDescending(x => x.CreatedAt)
                        : query.OrderBy(x => x.CreatedAt),

                    _ => query
                };
            }


            return await query
               .Skip((pageNumber - 1) * pageSize)
               .Take(pageSize)
               .ToListAsync();
        }

        public async Task<BookWriter?> GetByIdAsync(int id)
        {
            return await _context.BookWriters.FindAsync(id);
        }

        public async Task<bool> UpdateAsync(BookWriter writer)
        {
            var existingWritter = await _context.BookWriters.FindAsync(writer.Id);
            if (existingWritter == null)
            {
                return false;
            }

            existingWritter.FullName = writer.FullName;
            existingWritter.Email = writer.Email;
            existingWritter.Bio = writer.Bio;
            existingWritter.DateOfBirth = writer.DateOfBirth;
            existingWritter.Country = writer.Country;
            existingWritter.ImageUrl = writer.ImageUrl;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var writer = await _context.BookWriters.FindAsync(id);

            if (writer == null)
            {
                return false;
            }

            _context.BookWriters.Remove(writer);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}