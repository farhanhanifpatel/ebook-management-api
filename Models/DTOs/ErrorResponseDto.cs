namespace Book_System.Models.DTOs
{
    public class ErrorResponseDto
    {
        public bool Success { get; set; } = false;

        public string Message { get; set; }

        public string? Details { get; set; }
    }
}