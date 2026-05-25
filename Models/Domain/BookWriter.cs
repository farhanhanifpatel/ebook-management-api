namespace Book_System.Models.Domain
{
    public class BookWriter
    {
        public int Id { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Bio { get; set; }

        public DateTime DateOfBirth { get; set; }
        public string Country { get; set; }

        public string ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Book> Books { get; set; }
    }
}
