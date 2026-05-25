namespace Book_System.Models.Domain
{
    public class BookCover
    {
        public int Id { get; set; }

        public string ImageUrl { get; set; } 
        public string ThumbnailUrl { get; set; }

        public string ColorTheme { get; set; }
        public string DesignType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int BookId { get; set; }
        public Book Book { get; set; }
    }
}
