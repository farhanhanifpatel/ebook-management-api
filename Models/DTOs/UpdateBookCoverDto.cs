using Microsoft.AspNetCore.Http;

namespace Book_System.Models.DTOs
{
    public class UpdateBookCoverDto
    {
        public IFormFile? Image { get; set; }

        public IFormFile? Thumbnail { get; set; }

        public string? ColorTheme { get; set; }

        public string? DesignType { get; set; }
    }
}