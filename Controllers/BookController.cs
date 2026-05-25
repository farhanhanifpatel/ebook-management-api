using Book_System.Models.DTOs;
using Book_System.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Book_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _service;

        public BookController(IBookService service)
        {
            _service = service;
        }

        // CREATE BOOK
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromForm] CreateBookDto dto)
        {
            var result =
                await _service.CreateAsync(dto);

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Book created successfully",
                Data = result
            });
        }

        // GET ALL BOOKS
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] BookPaginationDto pagination)
        {
            var books =
                await _service.GetAllAsync(
                    pagination.PageNumber,
                    pagination.PageSize,
                    pagination.WriterId,
                    pagination.Search,
                    pagination.SortBy,
                    pagination.IsDescending);

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Books fetched successfully",
                Data = books
            });
        }

        // GET BOOK BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book =
                await _service.GetByIdAsync(id);

            if (book == null)
            {
                return NotFound(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Book not found",
                    Data = null
                });
            }

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Book fetched successfully",
                Data = book
            });
        }

        // UPDATE BOOK
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] UpdateBookDto dto)
        {
            var updatedBook =
                await _service.UpdateAsync(id, dto);

            if (updatedBook == null)
            {
                return NotFound(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Book not found",
                    Data = null
                });
            }

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Book updated successfully",
                Data = updatedBook
            });
        }

        // DELETE BOOK
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted =
                await _service.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Book not found",
                    Data = null
                });
            }

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Book deleted successfully",
                Data = null
            });
        }
    }
}