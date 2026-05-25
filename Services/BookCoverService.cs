using Book_System.Models.Domain;
using Book_System.Models.DTOs;
using Book_System.Repositories.Interfaces;
using Book_System.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace Book_System.Services
{
    public class BookCoverService : IBookCoverService
    {
        private readonly IBookCoverRepository _coverRepository;

        private readonly IBookRepository _bookRepository;

        private readonly IBlobService _blobService;

        public BookCoverService(
            IBookCoverRepository coverRepository,
            IBookRepository bookRepository,
            IBlobService blobService)
        {
            _coverRepository = coverRepository;

            _bookRepository = bookRepository;

            _blobService = blobService;
        }

        // CREATE COVER
        public async Task<BookCover> CreateAsync(
            CreateBookCoverDto dto)
        {
            // CHECK BOOK EXISTS
            var book =
                await _bookRepository
                    .GetByIdAsync(dto.BookId);

            if (book == null)
            {
                throw new Exception("Book not found");
            }

            // CHECK COVER ALREADY EXISTS
            var existingCover =
                await _coverRepository
                    .GetByBookIdAsync(dto.BookId);

            if (existingCover != null)
            {
                throw new Exception(
                    "Book cover already exists");
            }

            // UPLOAD MAIN IMAGE
            var imageUrl =
                await _blobService
                    .UploadAsync(dto.Image);

            // UPLOAD THUMBNAIL
            var thumbnailUrl =
                await _blobService
                    .UploadAsync(dto.Thumbnail);

            // CREATE ENTITY
            var cover = new BookCover
            {
                ImageUrl = imageUrl,
                ThumbnailUrl = thumbnailUrl,
                ColorTheme = dto.ColorTheme,
                DesignType = dto.DesignType,
                BookId = dto.BookId
            };

            return await _coverRepository
                .AddAsync(cover);
        }

        // GET BY BOOK ID
        public async Task<BookCover?> GetByBookIdAsync(
            int bookId)
        {
            return await _coverRepository
                .GetByBookIdAsync(bookId);
        }

        // GET BY ID
        public async Task<BookCover?> GetByIdAsync(
            int id)
        {
            return await _coverRepository
                .GetByIdAsync(id);
        }

        // UPDATE
        public async Task<BookCover?> UpdateAsync(
            int id,
            UpdateBookCoverDto dto)
        {
            var existingCover =
                await _coverRepository
                    .GetByIdAsync(id);

            if (existingCover == null)
            {
                return null;
            }

            // UPDATE IMAGE
            if (dto.Image != null)
            {
                existingCover.ImageUrl =
                    await _blobService
                        .UploadAsync(dto.Image);
            }

            // UPDATE THUMBNAIL
            if (dto.Thumbnail != null)
            {
                existingCover.ThumbnailUrl =
                    await _blobService
                        .UploadAsync(dto.Thumbnail);
            }

            // UPDATE OTHER FIELDS
            if (!string.IsNullOrWhiteSpace(
                dto.ColorTheme))
            {
                existingCover.ColorTheme =
                    dto.ColorTheme;
            }

            if (!string.IsNullOrWhiteSpace(
                dto.DesignType))
            {
                existingCover.DesignType =
                    dto.DesignType;
            }

            return await _coverRepository
                .UpdateAsync(existingCover);
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            return await _coverRepository
                .DeleteAsync(id);
        }
    }
}