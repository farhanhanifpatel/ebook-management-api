using Book_System.Models.DTOs;
using Book_System.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Book_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookCoverController : ControllerBase
    {
        private readonly IBookCoverService _service;

        public BookCoverController(
            IBookCoverService service)
        {
            _service = service;
        }

        // CREATE BOOK COVER
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromForm] CreateBookCoverDto dto)
        {
            var result =
                await _service.CreateAsync(dto);

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Book cover created successfully",
                Data = result
            });
        }

        // GET COVER BY BOOK ID
        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetByBookId(
            int bookId)
        {
            var cover =
                await _service.GetByBookIdAsync(bookId);

            if (cover == null)
            {
                return NotFound(
                    new ApiResponseDto<object>
                    {
                        Success = false,
                        Message = "Book cover not found",
                        Data = null
                    });
            }

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Book cover fetched successfully",
                Data = cover
            });
        }

        // GET COVER BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cover =
                await _service.GetByIdAsync(id);

            if (cover == null)
            {
                return NotFound(
                    new ApiResponseDto<object>
                    {
                        Success = false,
                        Message = "Book cover not found",
                        Data = null
                    });
            }

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Book cover fetched successfully",
                Data = cover
            });
        }

        // UPDATE BOOK COVER
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] UpdateBookCoverDto dto)
        {
            var updatedCover =
                await _service.UpdateAsync(id, dto);

            if (updatedCover == null)
            {
                return NotFound(
                    new ApiResponseDto<object>
                    {
                        Success = false,
                        Message = "Book cover not found",
                        Data = null
                    });
            }

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Book cover updated successfully",
                Data = updatedCover
            });
        }

        // DELETE BOOK COVER
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted =
                await _service.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(
                    new ApiResponseDto<object>
                    {
                        Success = false,
                        Message = "Book cover not found",
                        Data = null
                    });
            }

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Book cover deleted successfully",
                Data = null
            });
        }
    }
}