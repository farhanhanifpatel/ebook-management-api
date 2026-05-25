using Microsoft.AspNetCore.Http;
using System;

namespace Book_System.Models.DTOs
{
    public class UpdateBookDto
    {
        public string Title { get; set; }

        public string ISBN { get; set; }

        public string Genre { get; set; }

        public int Pages { get; set; }

        public decimal Price { get; set; }

        public DateTime PublishedDate { get; set; }

        public string Language { get; set; }

        public IFormFile? Image { get; set; }

        public bool IsAvailable { get; set; }

        public int BookWriterId { get; set; }
    }
}