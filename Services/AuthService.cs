using Book_System.Models.DTOs;
using Book_System.Models.Domain;
using Book_System.Repositories.Interfaces;
using Book_System.Services.Interfaces;
using System;
using System.Threading.Tasks;
using BCrypt.Net;

namespace Book_System.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;
        private readonly ITokenService _tokenService;

        public AuthService(
            IUserRepository repo,
            ITokenService tokenService)
        {
            _repo = repo;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _repo.GetByEmailAsync(dto.Email);

            if (user == null)
            {
                return null;
            }

            // Verify hashed password
            bool isPasswordValid =
                BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                return null;
            }

            var token = _tokenService.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                Role = user.Role,
                Expiration = DateTime.Now.AddMinutes(60)
            };
        }


        public async Task<string> RegisterAdminAsync(AdminRegisterDto dto)
        {
            if (dto == null)
                return "Invalid request data";

            var email = dto.Email?.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dto.Password))
                return "Email and password are required";

            if (dto.Password.Length < 6)
                return "Password must be at least 6 characters long";

            // Check existing user
            var existingUser = await _repo.GetByEmailAsync(email);

            if (existingUser != null)
                return "User already exists with this email";

            // Create admin user
            var adminUser = new User
            {
                Id = Guid.NewGuid(),
                Name = dto.Name?.Trim(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "Admin",
                //CreatedAt = DateTime.UtcNow
            };

            await _repo.CreateUserAsync(adminUser);

            return "Admin registered successfully";
        }
    }
}