namespace Book_System.Models.DTOs
{
    public class BookPaginationDto
    {
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string? Search { get; set; }

        public string? SortBy { get; set; }

        public bool IsDescending { get; set; } = false;

        public int WriterId { get; set; } = 0;
    }
}   