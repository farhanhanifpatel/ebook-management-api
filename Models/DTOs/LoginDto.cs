using Microsoft.AspNetCore.Http;
using System;

namespace Book_System.Models.DTOs
{
    public class LoginDto
    {
        public string Email { get; set; }

        public string Password { get; set; }
    }
}