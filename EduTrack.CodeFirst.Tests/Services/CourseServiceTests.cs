
using EduTrack.CodeFirst.API.DTOs.Courses;
using EduTrack.CodeFirst.API.Interfaces.Repositories;
using EduTrack.CodeFirst.API.Models;
using EduTrack.CodeFirst.API.Services;
using Moq;
using Xunit;

namespace EduTrack.CodeFirst.Tests.Services
{
    public class CourseServiceTests
    {
        private readonly Mock<ICourseRepository> _repository;

        private readonly Mock<ICategoryRepository> _categories;

        private readonly CourseService _service;

        public CourseServiceTests()
        {
            _repository = new Mock<ICourseRepository>();

            _categories = new Mock<ICategoryRepository>();

            _service = new CourseService(
                _repository.Object,
                _categories.Object);
        }

        private static CreateCourseDto CreateDto()
        {
            return new CreateCourseDto
            {
                CourseName = "Entity Framework Core",
                Description = "Learn EF Core and LINQ",
                CategoryId = 2
            };
        }

        // TEST 1 - Create valid course

        [Fact]
        public async Task Create_ValidCourse_ReturnsId()
        {
            var dto = CreateDto();

            _categories
                .Setup(r => r.ExistsAsync(2))
                .ReturnsAsync(true);

            _repository
                .Setup(r => r.CreateAsync(It.IsAny<Course>()))
                .ReturnsAsync(10);

            int result =
                await _service.CreateAsync(dto, 1);

            Assert.Equal(10, result);

            _repository.Verify(
                r => r.CreateAsync(It.Is<Course>(
                    c => c.CourseName == dto.CourseName &&
                         c.CreatedBy == 1 &&
                         c.CategoryId == 2)),
                Times.Once);
        }

        // TEST 2 - Invalid category

        [Fact]
        public async Task Create_InvalidCategory_ThrowsException()
        {
            var dto = CreateDto();

            _categories
                .Setup(r => r.ExistsAsync(2))
                .ReturnsAsync(false);

            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateAsync(dto, 1));

            _repository.Verify(
                r => r.CreateAsync(It.IsAny<Course>()),
                Times.Never);
        }

        // TEST 3 - Update existing course

        [Fact]
        public async Task Update_ExistingCourse_ReturnsTrue()
        {
            var course = new Course
            {
                CourseId = 1,
                CourseName = "Old Course",
                CategoryId = 1
            };

            _repository
                .Setup(r => r.GetTrackedAsync(1))
                .ReturnsAsync(course);

            _categories
                .Setup(r => r.ExistsAsync(2))
                .ReturnsAsync(true);

            _repository
                .Setup(r => r.UpdateAsync(course))
                .Returns(Task.CompletedTask);

            var dto = new UpdateCourseDto
            {
                CourseName = "Advanced EF Core",
                Description = "Learn advanced EF Core",
                CategoryId = 2
            };

            bool result =
                await _service.UpdateAsync(1, dto);

            Assert.True(result);
            Assert.Equal(dto.CourseName, course.CourseName);
            Assert.Equal(2, course.CategoryId);
            Assert.NotNull(course.UpdatedAt);

            _repository.Verify(
                r => r.UpdateAsync(course),
                Times.Once);
        }

        // TEST 4 - Update non-existing course

        [Fact]
        public async Task Update_UnknownCourse_ReturnsFalse()
        {
            _repository
                .Setup(r => r.GetTrackedAsync(999))
                .ReturnsAsync((Course?)null);

            bool result = await _service.UpdateAsync(
                999, new UpdateCourseDto());

            Assert.False(result);

            _repository.Verify(
                r => r.UpdateAsync(It.IsAny<Course>()),
                Times.Never);
        }

        // TEST 5 - Delete existing course

        [Fact]
        public async Task Delete_ExistingCourse_ReturnsTrue()
        {
            var course = new Course
            {
                CourseId = 1,
                CourseName = "Test Course"
            };

            _repository
                .Setup(r => r.GetTrackedAsync(1))
                .ReturnsAsync(course);

            _repository
                .Setup(r => r.DeleteAsync(course))
                .Returns(Task.CompletedTask);

            bool result =
                await _service.DeleteAsync(1);

            Assert.True(result);

            _repository.Verify(
                r => r.DeleteAsync(course),
                Times.Once);
        }
    }
}
