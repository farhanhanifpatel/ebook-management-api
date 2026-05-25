using Book_System.Models.DTOs;
using Book_System.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Book_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookWriterController : ControllerBase
    {
        private readonly IBookWriterService _service;

        public BookWriterController(
            IBookWriterService service)
        {
            _service = service;
        }

        // CREATE WRITER
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromForm] CreateWriterDto dto)
        {
            var result =
                await _service.CreateAsync(dto);

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Writer created successfully",
                Data = result
            });
        }

        // GET ALL WRITERS
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] PaginationDto pagination)
        {
            var writers =
                await _service.GetAllAsync(
                    pagination.PageNumber,
                    pagination.PageSize,
                    pagination.Search,
                    pagination.SortBy,
                    pagination.IsDescending);

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Writers fetched successfully",
                Data = writers
            });
        }

        // GET WRITER BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var writer =
                await _service.GetByIdAsync(id);

            if (writer == null)
            {
                return NotFound(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Writer not found",
                    Data = null
                });
            }

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Writer fetched successfully",
                Data = writer
            });
        }

        // UPDATE WRITER
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] UpdateWriterDto dto)
        {
            var updatedWriter =
                await _service.UpdateAsync(id, dto);

            if (updatedWriter == null)
            {
                return NotFound(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Writer not found",
                    Data = null
                });
            }

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Writer updated successfully",
                Data = updatedWriter
            });
        }

        // DELETE WRITER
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
                    Message = "Writer not found",
                    Data = null
                });
            }

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Writer deleted successfully",
                Data = null
            });
        }
    }
}