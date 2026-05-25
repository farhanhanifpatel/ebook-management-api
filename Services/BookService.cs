using Book_System.Models.Domain;
using Book_System.Models.DTOs;
using Book_System.Repositories.Interfaces;
using Book_System.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Book_System.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;

        private readonly IBlobService _blobService;

        private readonly IBookWriterRepository _writerRepo;

        public BookService(
            IBookRepository repo,
            IBlobService blobService,
            IBookWriterRepository writerRepo)
        {
            _repo = repo;

            _blobService = blobService;

            _writerRepo = writerRepo;
        }

        // CREATE BOOK
        public async Task<Book?> CreateAsync(CreateBookDto dto)
        {
            // Check writer exists
            var writer =
                await _writerRepo.GetByIdAsync(dto.BookWriterId);

            if (writer == null)
            {
                return null;
            }

            string imageUrl = string.Empty;

            // Upload image
            if (dto.Image != null)
            {
                imageUrl =
                    await _blobService.UploadAsync(dto.Image);
            }

            var book = new Book
            {
                Title = dto.Title,

                ISBN = dto.ISBN,

                Genre = dto.Genre,

                Pages = dto.Pages,

                Price = dto.Price,

                PublishedDate = dto.PublishedDate,

                Language = dto.Language,

                ImageUrl = imageUrl,

                BookWriterId = dto.BookWriterId
            };

            await _repo.AddAsync(book);

            return book;
        }

        // GET ALL BOOKS
        public async Task<List<Book>> GetAllAsync(
            int pageNumber,
            int pageSize,
             int writerId,
            string? search,
            string? sortBy,
            bool isDescending)
        {
            return await _repo.GetAllAsync(
                pageNumber,
                pageSize,
                writerId,
                search,
                sortBy,
                isDescending);
        }

        // GET BOOK BY ID
        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        // UPDATE BOOK
        public async Task<Book?> UpdateAsync(
            int id,
            UpdateBookDto dto)
        {
            var existingBook =
                await _repo.GetByIdAsync(id);

            if (existingBook == null)
            {
                return null;
            }

            // Check writer exists
            var writer =
                await _writerRepo.GetByIdAsync(dto.BookWriterId);

            if (writer == null)
            {
                throw new Exception("Writer not found");
            }

            string imageUrl = existingBook.ImageUrl;

            // Upload new image if exists
            if (dto.Image != null)
            {
                imageUrl =
                    await _blobService.UploadAsync(dto.Image);
            }

            existingBook.Title = dto.Title;

            existingBook.ISBN = dto.ISBN;

            existingBook.Genre = dto.Genre;

            existingBook.Pages = dto.Pages;

            existingBook.Price = dto.Price;

            existingBook.PublishedDate =
                dto.PublishedDate;

            existingBook.Language = dto.Language;

            existingBook.ImageUrl = imageUrl;

            existingBook.IsAvailable =
                dto.IsAvailable;

            existingBook.BookWriterId =
                dto.BookWriterId;

            var updated =
                await _repo.UpdateAsync(existingBook);

            if (!updated)
            {
                return null;
            }

            return existingBook;
        }

        // DELETE BOOK
        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}