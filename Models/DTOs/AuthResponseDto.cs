using System;

namespace Book_System.Models.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; }

        public DateTime Expiration { get; set; }

        public string Role { get; set; }
    }
}