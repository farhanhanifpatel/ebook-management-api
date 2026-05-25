namespace Book_System.Models.Domain
{
    public class Book
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string ISBN { get; set; }
        public string Genre { get; set; }

        public int Pages { get; set; }
        public decimal Price { get; set; }

        public DateTime PublishedDate { get; set; }
        public string? Language { get; set; }

        public string? ImageUrl { get; set; } 

        public bool IsAvailable { get; set; } = true;

        public int BookWriterId { get; set; }
        public BookWriter BookWriter { get; set; }

        public BookCover BookCover { get; set; }
    }
}
