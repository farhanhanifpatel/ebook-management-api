using Book_System.Models.DTOs;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace Book_System.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        private readonly IWebHostEnvironment _environment;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IWebHostEnvironment environment)
        {
            _next = next;

            _logger = logger;

            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);

                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(
           HttpContext context,
           Exception exception)
        {
            context.Response.ContentType =
                "application/json";

            context.Response.StatusCode =
                (int)HttpStatusCode.InternalServerError;

            var response = new ErrorResponseDto
            {
                Message = exception.Message
            };

            // Show details only in development
            if (_environment.IsDevelopment())
            {
                response.Details =
                    exception.StackTrace;
            }

            var jsonResponse =
                JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(
                jsonResponse);
        }

    }
}