using Microsoft.EntityFrameworkCore;
using Book_System.Models.Domain; // adjust namespace if needed

namespace Book_System.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<BookWriter> BookWriters { get; set; }
        public DbSet<BookCover> BookCovers { get; set; }
        public DbSet<User> Users { get; set; }
    }
}