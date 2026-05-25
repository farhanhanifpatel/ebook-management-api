using Microsoft.AspNetCore.Http;
using System;

namespace Book_System.Models.DTOs
{
    public class UpdateWriterDto
    {
        public string FullName { get; set; }

        public string Email { get; set; }

        public string Bio { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Country { get; set; }

        public IFormFile? Image { get; set; }
    }
}