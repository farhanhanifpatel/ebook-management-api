using Microsoft.AspNetCore.Http;
using System;

namespace Book_System.Models.DTOs
{
    public class AdminRegisterDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}