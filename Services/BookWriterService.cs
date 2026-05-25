using Book_System.Models.Domain;
using Book_System.Models.DTOs;
using Book_System.Repositories.Interfaces;
using Book_System.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Book_System.Services
{
    public class BookWriterService : IBookWriterService
    {
        private readonly IBookWriterRepository _repo;
        private readonly IBlobService _blobService;

        public BookWriterService(IBookWriterRepository repo, IBlobService blobService)
        {
            _repo = repo;
            _blobService = blobService;
        }

        public async Task<BookWriter> CreateAsync(CreateWriterDto dto)
        {
            string imageUrl = null;

            if (dto.Image != null)
            {
                imageUrl = await _blobService.UploadAsync(dto.Image);
            }

            var writer = new BookWriter
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Bio = dto.Bio,
                DateOfBirth = dto.DateOfBirth,
                Country = dto.Country,
                ImageUrl = imageUrl
            };

            await _repo.AddAsync(writer);

            return writer;
        }

        public async Task<List<BookWriter>> GetAllAsync(int pageNumber, int pageSize, string? search, string? sortBy,
    bool isDescending)
        {
            return await _repo.GetAllAsync(pageNumber,pageSize, search, sortBy,
        isDescending);
        }

        public async Task<BookWriter?> GetByIdAsync(int id)
        { 
            return await _repo.GetByIdAsync(id);
        }

        public async Task<BookWriter?> UpdateAsync(int id, UpdateWriterDto dto)
        {
            var existingWriter = await _repo.GetByIdAsync(id);

            if (existingWriter == null)
            {
                return null;
            }

            string imageUrl = existingWriter.ImageUrl;

            if (dto.Image != null)
            {
                imageUrl = await _blobService.UploadAsync(dto.Image);
            }

            existingWriter.FullName = dto.FullName;
            existingWriter.Email = dto.Email;
            existingWriter.Bio = dto.Bio;
            existingWriter.DateOfBirth = dto.DateOfBirth;
            existingWriter.Country = dto.Country;
            existingWriter.ImageUrl = imageUrl;

            var updated = await _repo.UpdateAsync(existingWriter);

            if (!updated)
            {
                return null;
            }

            return existingWriter;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}