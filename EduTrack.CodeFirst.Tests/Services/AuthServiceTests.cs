
using EduTrack.CodeFirst.API.DTOs.Auth;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using EduTrack.CodeFirst.API.Interfaces.Services;
using EduTrack.CodeFirst.API.Models;
using EduTrack.CodeFirst.API.Services;
using Microsoft.AspNetCore.Identity;
using Moq;
using Xunit;

namespace EduTrack.CodeFirst.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _repository;

        private readonly Mock<IJwtService> _jwtService;

        private readonly PasswordHasher<User> _passwordHasher;

        private readonly AuthService _service;

        public AuthServiceTests()
        {
            _repository = new Mock<IUserRepository>();

            _jwtService = new Mock<IJwtService>();

            _passwordHasher = new PasswordHasher<User>();

            _service = new AuthService(
                _repository.Object,
                _jwtService.Object,
                _passwordHasher);
        }

        private static RegisterDto CreateRegistration()
        {
            return new RegisterDto
            {
                Name = "Test Teacher",
                Email = "teacher@example.com",
                Password = "DemoTeacher@123",
                Designation = "Teacher",
                DateOfBirth = new DateOnly(1995, 6, 15)
            };
        }

        // TEST 1 - Successful registration

        [Fact]
        public async Task Register_ValidUser_ReturnsProfile()
        {
            var dto = CreateRegistration();

            _repository
                .Setup(r => r.EmailExistsAsync(dto.Email))
                .ReturnsAsync(false);

            _repository
                .Setup(r => r.CreateAsync(It.IsAny<User>()))
                .Callback<User>(u => u.UserId = 1)
                .ReturnsAsync(true);

            var result =
                await _service.RegisterAsync(dto);

            Assert.NotNull(result);
            Assert.Equal(1, result.UserId);
            Assert.Equal(dto.Name, result.Name);
            Assert.Equal(dto.Email, result.Email);

            _repository.Verify(
                r => r.CreateAsync(It.Is<User>(
                    u => u.PasswordHash != dto.Password &&
                         !string.IsNullOrWhiteSpace(u.PasswordHash))),
                Times.Once);
        }

        // TEST 2 - Duplicate registration

        [Fact]
        public async Task Register_DuplicateEmail_ReturnsNull()
        {
            var dto = CreateRegistration();

            _repository
                .Setup(r => r.EmailExistsAsync(dto.Email))
                .ReturnsAsync(true);

            var result =
                await _service.RegisterAsync(dto);

            Assert.Null(result);

            _repository.Verify(
                r => r.CreateAsync(It.IsAny<User>()),
                Times.Never);
        }

        // TEST 3 - Successful login

        [Fact]
        public async Task Login_ValidCredentials_ReturnsToken()
        {
            var user = new User
            {
                UserId = 1,
                Name = "Test Teacher",
                Email = "teacher@example.com",
                Designation = "Teacher"
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user, "DemoTeacher@123");

            _repository
                .Setup(r => r.GetByEmailAsync(user.Email))
                .ReturnsAsync(user);

            _jwtService
                .Setup(j => j.GenerateToken(user))
                .Returns("test-jwt-token");

            var result = await _service.LoginAsync(
                new LoginDto
                {
                    Email = user.Email,
                    Password = "DemoTeacher@123"
                });

            Assert.NotNull(result);
            Assert.Equal("test-jwt-token", result.Token);
            Assert.Equal("Teacher", result.User.Designation);
        }

        // TEST 4 - Incorrect password

        [Fact]
        public async Task Login_InvalidPassword_ReturnsNull()
        {
            var user = new User
            {
                UserId = 1,
                Email = "teacher@example.com"
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(
                    user, "DemoTeacher@123");

            _repository
                .Setup(r => r.GetByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var result = await _service.LoginAsync(
                new LoginDto
                {
                    Email = user.Email,
                    Password = "WrongPassword"
                });

            Assert.Null(result);

            _jwtService.Verify(
                j => j.GenerateToken(It.IsAny<User>()),
                Times.Never);
        }

        // TEST 5 - Non-existing user profile

        [Fact]
        public async Task GetProfile_UnknownUser_ReturnsNull()
        {
            _repository
                .Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((User?)null);

            var result =
                await _service.GetProfileAsync(999);

            Assert.Null(result);
        }
    }
}
