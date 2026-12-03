
using EduTrack.CodeFirst.API.DTOs.Auth;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using EduTrack.CodeFirst.API.Interfaces.Services;
using EduTrack.CodeFirst.API.Models;
using Microsoft.AspNetCore.Identity;

namespace EduTrack.CodeFirst.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repository;

        private readonly IJwtService _jwtService;

        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(
            IUserRepository repository,
            IJwtService jwtService,
            IPasswordHasher<User> passwordHasher)
        {
            _repository = repository;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
        }

        // =====================================
        // 1. REGISTER USER
        // =====================================

        public async Task<UserProfileDto?> RegisterAsync(
            RegisterDto dto)
        {
            string email = dto.Email.Trim().ToLowerInvariant();

            bool exists =
                await _repository.EmailExistsAsync(email);

            if (exists)
            {
                return null;
            }

            var user = new User
            {
                Name = dto.Name.Trim(),

                DateOfBirth = dto.DateOfBirth!.Value,

                Designation = dto.Designation,

                Email = email,

                CreatedAt = DateTime.UtcNow
            };

            // Hash password before saving

            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user,
                    dto.Password);

            bool created =
                await _repository.CreateAsync(user);

            if (!created)
            {
                return null;
            }

            return MapProfile(user);
        }

        // =====================================
        // 2. LOGIN USER
        // =====================================

        public async Task<AuthResponseDto?> LoginAsync(
            LoginDto dto)
        {
            string email =
                dto.Email.Trim().ToLowerInvariant();

            var user =
                await _repository.GetByEmailAsync(email);

            if (user == null)
            {
                return null;
            }

            var verification =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    dto.Password);

            if (verification ==
                PasswordVerificationResult.Failed)
            {
                return null;
            }

            string token =
                _jwtService.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                User = MapProfile(user)
            };
        }

        // =====================================
        // 3. RETRIEVE USER PROFILE
        // =====================================

        public async Task<UserProfileDto?> GetProfileAsync(
            int userId)
        {
            var user =
                await _repository.GetByIdAsync(userId);

            return user == null
                ? null
                : MapProfile(user);
        }

        // =====================================
        // 4. MAP ENTITY TO DTO
        // =====================================

        private static UserProfileDto MapProfile(User user)
        {
            return new UserProfileDto
            {
                UserId = user.UserId,

                Name = user.Name,

                DateOfBirth = user.DateOfBirth,

                Designation = user.Designation,

                Email = user.Email
            };
        }
    }
}
